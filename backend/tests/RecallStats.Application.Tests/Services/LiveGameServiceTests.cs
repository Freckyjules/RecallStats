using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la détection de la partie en cours par <see cref="LiveGameService"/>.</summary>
public class LiveGameServiceTests
{
    private readonly FakePlayedMatchRepository _matches;
    private readonly FakeMatchupNoteRepository _notes;
    private readonly FakeRequestedPlayer _device;
    private readonly FakeTimeProvider _time;
    private readonly LiveGameService _service;
    private LiveClientGameDto? _game;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, aucune partie n'a été lue.</summary>
    public LiveGameServiceTests()
    {
        _device = new FakeRequestedPlayer { Account = Account("puuid", "Zephyr") };
        _game = null;
        _matches = new FakePlayedMatchRepository();
        _notes = new FakeMatchupNoteRepository();
        FakeChampionCatalog champions = new FakeChampionCatalog();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new LiveGameService(_device, champions, new MatchupService(_device, _matches, new FakeGameDebriefRepository(), champions, new FakeItemCatalog()), _matches, _notes, new LiveGameTracker(), _time);
    }

    /// <summary>Le mode et le joueur décident de la situation annoncée.</summary>
    /// <param name="mode">Mode annoncé par le jeu.</param>
    /// <param name="riotId">Joueur de la machine ; <c>null</c> en spectateur.</param>
    /// <param name="expected">Situation attendue.</param>
    [Theory]
    [InlineData("CLASSIC", "zephyr#euw", LiveGameStatus.InGame)]
    [InlineData("SWIFTPLAY", "Zephyr#EUW", LiveGameStatus.InGame)]
    [InlineData("ARAM", "Zephyr#EUW", LiveGameStatus.UnsupportedMode)]
    [InlineData("CLASSIC", "Nova#EUW", LiveGameStatus.OtherAccount)]
    [InlineData("PRACTICETOOL", "Zephyr#EUW", LiveGameStatus.Waiting)]
    [InlineData("CLASSIC", null, LiveGameStatus.Waiting)]
    public async Task ObserveAsync_ShouldDescribeSituation(string mode, string? riotId, LiveGameStatus expected)
    {
        _game = Game(mode, riotId);

        LiveGameDto game = await GetValueAsync();

        Assert.Equal(expected, game.Status);
    }

    /// <summary>Une observation manquée ne termine pas la partie.</summary>
    [Fact]
    public async Task GetAsync_ShouldStayInGame_WhenOneObservationIsMissing()
    {
        _game = Game("CLASSIC", "Zephyr#EUW");
        await GetValueAsync();
        _game = null;
        _time.Advance(TimeSpan.FromSeconds(5));

        LiveGameDto game = await GetValueAsync();

        Assert.Equal(LiveGameStatus.InGame, game.Status);
        Assert.Equal("Ahri", game.Champion?.Name);
    }

    /// <summary>L'application PC fermée puis rouverte pendant la partie retrouve l'adversaire choisi, même si la fin a été annoncée entre-temps.</summary>
    [Fact]
    public async Task ObserveAsync_ShouldResumeGame_WhenObservationsComeBack()
    {
        _game = LaneGame(LaneRole.Mid);
        await GetValueAsync();
        await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Garen" }, CancellationToken.None);
        _time.Advance(TimeSpan.FromMinutes(1));
        Result<LiveGameDto> closed = await _service.GetAsync(CancellationToken.None);
        _game.GameTimeSeconds += 60;

        LiveGameDto reopened = await GetValueAsync();

        Assert.Equal(LiveGameStatus.Waiting, closed.Value.Status);
        Assert.Equal("Garen", reopened.Matchup?.Opponent.Name);
        Assert.Null(reopened.NotePrompt);
    }

    /// <summary>À la fin de la partie, une note est proposée jusqu'à ce qu'elle soit écartée.</summary>
    [Fact]
    public async Task GetAsync_ShouldProposeNote_UntilDismissed_WhenGameEnds()
    {
        await PlayAndEndAsync("CLASSIC");

        LiveGameDto ended = await GetValueAsync();
        await _service.DismissNotePromptAsync(CancellationToken.None);
        LiveGameDto dismissed = await GetValueAsync();

        Assert.Equal("Ahri", ended.NotePrompt?.Champion.Name);
        Assert.Null(dismissed.NotePrompt);
    }

    /// <summary>La partie d'un joueur ne remplace pas celle d'un autre, et écarter sa note n'écarte pas celle de l'autre.</summary>
    [Fact]
    public async Task ObserveAsync_ShouldKeepOneGamePerPlayer()
    {
        await PlayAndEndAsync("CLASSIC");
        _device.Account = Account("autre", "Nova");
        _game = Game("CLASSIC", "Nova#EUW");
        LiveGameDto nova = await GetValueAsync();
        await _service.DismissNotePromptAsync(CancellationToken.None);
        _game = null;
        _device.Account = Account("puuid", "Zephyr");

        LiveGameDto zephyr = await GetValueAsync();

        Assert.Equal("Lux", nova.Champion?.Name);
        Assert.Equal("Ahri", zephyr.NotePrompt?.Champion.Name);
    }

    /// <summary>Regarder un compte en jouant avec un autre ne touche pas à la partie du compte regardé.</summary>
    [Fact]
    public async Task ObserveAsync_ShouldKeepGameOfDisplayedPlayer_WhenAnotherAccountPlays()
    {
        _game = Game("CLASSIC", "Zephyr#EUW");
        await GetValueAsync();
        _game = Game("CLASSIC", "Nova#EUW");
        await GetValueAsync();
        _game = null;

        LiveGameDto zephyr = await GetValueAsync();

        Assert.Equal(LiveGameStatus.InGame, zephyr.Status);
        Assert.Equal("Ahri", zephyr.Champion?.Name);
    }

    /// <summary>La fin d'une partie sans matchup de lane ne propose pas de note.</summary>
    [Fact]
    public async Task GetAsync_ShouldNotProposeNote_WhenModeIsNotSupported()
    {
        await PlayAndEndAsync("ARAM");

        LiveGameDto game = await GetValueAsync();

        Assert.Null(game.NotePrompt);
    }

    /// <summary>L'adversaire est l'ennemi du même rôle, avec l'historique joué contre lui dans ce rôle, remakes exclus.</summary>
    [Fact]
    public async Task ObserveAsync_ShouldDescribeMatchupAgainstSameRole()
    {
        _game = LaneGame(LaneRole.Mid);
        AddMatch("Zed", LaneRole.Mid, true, MatchQueue.SoloDuo);
        AddMatch("Zed", LaneRole.Mid, false, MatchQueue.Normal);
        AddMatch("Zed", LaneRole.Mid, true, MatchQueue.SoloDuo, isRemake: true);
        AddMatch("Zed", LaneRole.Top, true, MatchQueue.SoloDuo);

        LiveGameDto game = await GetValueAsync();

        Assert.Equal("Zed", game.Matchup?.Opponent.Name);
        Assert.Equal(2, game.Matchup?.Games);
        Assert.Equal(50.0, game.Matchup?.WinRate);
    }

    /// <summary>Seules les cinq notes les plus récentes du matchup sont affichées, avec le nombre total.</summary>
    [Fact]
    public async Task ObserveAsync_ShouldShowFiveMostRecentNotes_OfTheMatchup()
    {
        _game = LaneGame(LaneRole.Mid);
        for (int day = 1; day <= 6; day++)
        {
            AddNote("Zed", $"note {day}", day);
        }

        AddNote("Garen", "autre matchup", 9);

        LiveGameDto game = await GetValueAsync();

        Assert.Equal(6, game.NotesCount);
        Assert.Equal(new[] { "note 6", "note 5", "note 4", "note 3", "note 2" }, game.RecentNotes.Select(n => n.Text));
    }

    /// <summary>L'adversaire corrigé à la main est gardé aux regards suivants, jusqu'à la partie suivante.</summary>
    [Fact]
    public async Task ChooseOpponentAsync_ShouldKeepChoice_UntilNextGame()
    {
        _game = LaneGame(LaneRole.Mid);
        await GetValueAsync();
        Result<LiveGameDto> chosen = await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Garen" }, CancellationToken.None);
        LiveGameDto later = await GetValueAsync();
        _time.Advance(TimeSpan.FromHours(1));

        LiveGameDto nextGame = await GetValueAsync();

        Assert.Equal("Garen", chosen.Value.Matchup?.Opponent.Name);
        Assert.Equal("Garen", later.Matchup?.Opponent.Name);
        Assert.Equal("Zed", nextGame.Matchup?.Opponent.Name);
    }

    /// <summary>Quand le jeu ne donne pas mon rôle, il faut le choisir avec l'adversaire.</summary>
    [Fact]
    public async Task ChooseOpponentAsync_ShouldRequireRole_WhenGameDoesNotGiveIt()
    {
        _game = LaneGame(null);
        LiveGameDto before = await GetValueAsync();

        Result<LiveGameDto> withoutRole = await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Zed" }, CancellationToken.None);
        Result<LiveGameDto> withRole = await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Zed", Role = LaneRole.Top }, CancellationToken.None);

        Assert.True(before.NeedsRole);
        Assert.Null(before.Matchup);
        Assert.Equal(LiveGameErrors.MissingRole, withoutRole.Error);
        Assert.Equal(LaneRole.Top, withRole.Value.Matchup?.Role);
    }

    /// <summary>Un champion absent de l'équipe ennemie est refusé, comme un choix sans partie en cours.</summary>
    [Fact]
    public async Task ChooseOpponentAsync_ShouldFail_WhenChampionIsNotAnEnemyOrNoGame()
    {
        Result<LiveGameDto> withoutGame = await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Zed" }, CancellationToken.None);
        _game = LaneGame(LaneRole.Mid);
        await GetValueAsync();

        Result<LiveGameDto> notAnEnemy = await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Jinx" }, CancellationToken.None);

        Assert.Equal(LiveGameErrors.NotInGame, withoutGame.Error);
        Assert.Equal(LiveGameErrors.UnknownOpponent, notAnEnemy.Error);
    }

    private static TrackedAccount Account(string puuid, string gameName)
    {
        return new TrackedAccount { Puuid = puuid, GameName = gameName, TagLine = "EUW", Region = "EUW" };
    }

    private static LiveClientGameDto LaneGame(LaneRole? role)
    {
        LiveClientGameDto game = new LiveClientGameDto { GameMode = "CLASSIC", ActiveRiotId = "Zephyr#EUW", GameTimeSeconds = 30 };
        game.Players.Add(new LiveClientPlayerDto { RiotId = "Zephyr#EUW", ChampionId = "Ahri", Team = "ORDER", Role = role });
        game.Players.Add(new LiveClientPlayerDto { RiotId = "a#1", ChampionId = "Garen", Team = "CHAOS", Role = role is null ? null : LaneRole.Top });
        game.Players.Add(new LiveClientPlayerDto { RiotId = "b#1", ChampionId = "Zed", Team = "CHAOS", Role = role is null ? null : LaneRole.Mid });
        return game;
    }

    private void AddNote(string opponent, string text, int day)
    {
        _notes.Notes.Add(new MatchupNote
        {
            Id = _notes.Notes.Count + 1,
            Puuid = "puuid",
            ChampionId = "Ahri",
            OpponentId = opponent,
            Role = LaneRole.Mid,
            Text = text,
            OccurredAt = new DateTimeOffset(2026, 12, day, 12, 0, 0, TimeSpan.Zero),
            Win = true
        });
    }

    private void AddMatch(string opponent, LaneRole role, bool win, MatchQueue queue, bool isRemake = false)
    {
        _matches.Matches.Add(new PlayedMatch
        {
            MatchId = $"EUW1_{_matches.Matches.Count}",
            Puuid = "puuid",
            Queue = queue,
            Role = role,
            Win = win,
            IsRemake = isRemake,
            ChampionName = "Ahri",
            OpponentChampionName = opponent
        });
    }

    private async Task PlayAndEndAsync(string mode)
    {
        _game = Game(mode, "Zephyr#EUW");
        await GetValueAsync();
        _game = null;
        _time.Advance(TimeSpan.FromMinutes(1));
    }

    private static LiveClientGameDto Game(string mode, string? riotId)
    {
        LiveClientGameDto game = new LiveClientGameDto { GameMode = mode, ActiveRiotId = riotId, GameTimeSeconds = 30 };
        game.Players.Add(new LiveClientPlayerDto { RiotId = "Zephyr#EUW", ChampionId = "Ahri", Team = "ORDER" });
        game.Players.Add(new LiveClientPlayerDto { RiotId = "Nova#EUW", ChampionId = "Lux", Team = "CHAOS" });
        return game;
    }

    // Comme l'application PC : la partie lue est envoyée ; sans partie, la situation est seulement demandée.
    private async Task<LiveGameDto> GetValueAsync()
    {
        Result<LiveGameDto> result = _game is null ? await _service.GetAsync(CancellationToken.None) : await _service.ObserveAsync(_game, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
