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
    private readonly FakeLiveClient _client;
    private readonly FakePlayedMatchRepository _matches;
    private readonly FakeMatchupNoteRepository _notes;
    private readonly FakeTimeProvider _time;
    private readonly LiveGameService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, le jeu est fermé.</summary>
    public LiveGameServiceTests()
    {
        FakeTrackedAccountRepository accounts = new FakeTrackedAccountRepository();
        accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _client = new FakeLiveClient();
        _matches = new FakePlayedMatchRepository();
        _notes = new FakeMatchupNoteRepository();
        FakeChampionCatalog champions = new FakeChampionCatalog();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new LiveGameService(accounts, _client, champions, new MatchupService(accounts, _matches, champions), _matches, _notes, new LiveGameTracker(), _time);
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
    public async Task GetAsync_ShouldDescribeSituation(string mode, string? riotId, LiveGameStatus expected)
    {
        _client.Game = Game(mode, riotId);

        LiveGameDto game = await GetValueAsync();

        Assert.Equal(expected, game.Status);
    }

    /// <summary>Une réponse manquée du jeu ne termine pas la partie.</summary>
    [Fact]
    public async Task GetAsync_ShouldStayInGame_WhenClientMissesOneAnswer()
    {
        _client.Game = Game("CLASSIC", "Zephyr#EUW");
        await GetValueAsync();
        _client.Game = null;
        _time.Advance(TimeSpan.FromSeconds(5));

        LiveGameDto game = await GetValueAsync();

        Assert.Equal(LiveGameStatus.InGame, game.Status);
        Assert.Equal("Ahri", game.Champion?.Name);
    }

    /// <summary>À la fin de la partie, une note est proposée jusqu'à ce qu'elle soit écartée.</summary>
    [Fact]
    public async Task GetAsync_ShouldProposeNote_UntilDismissed_WhenGameEnds()
    {
        await PlayAndEndAsync("CLASSIC");

        LiveGameDto ended = await GetValueAsync();
        _service.DismissNotePrompt();
        LiveGameDto dismissed = await GetValueAsync();

        Assert.Equal("Ahri", ended.NotePrompt?.Champion.Name);
        Assert.Null(dismissed.NotePrompt);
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
    public async Task GetAsync_ShouldDescribeMatchupAgainstSameRole()
    {
        _client.Game = LaneGame(LaneRole.Mid);
        AddMatch("Zed", LaneRole.Mid, true, MatchQueue.SoloDuo);
        AddMatch("Zed", LaneRole.Mid, false, MatchQueue.Normal);
        AddMatch("Zed", LaneRole.Mid, true, MatchQueue.SoloDuo, isRemake: true);
        AddMatch("Zed", LaneRole.Top, true, MatchQueue.SoloDuo);

        LiveGameDto game = await GetValueAsync();

        Assert.Equal("Zed", game.Matchup?.Opponent.Name);
        Assert.Equal(2, game.Matchup?.Games);
        Assert.Equal(50.0, game.Matchup?.WinRate);
    }

    /// <summary>Seules les trois notes les plus récentes du matchup sont affichées, avec le nombre total.</summary>
    [Fact]
    public async Task GetAsync_ShouldShowThreeMostRecentNotes_OfTheMatchup()
    {
        _client.Game = LaneGame(LaneRole.Mid);
        for (int day = 1; day <= 4; day++)
        {
            AddNote("Zed", $"note {day}", day);
        }

        AddNote("Garen", "autre matchup", 9);

        LiveGameDto game = await GetValueAsync();

        Assert.Equal(4, game.NotesCount);
        Assert.Equal(new[] { "note 4", "note 3", "note 2" }, game.RecentNotes.Select(n => n.Text));
    }

    /// <summary>L'adversaire corrigé à la main est gardé aux regards suivants, jusqu'à la partie suivante.</summary>
    [Fact]
    public async Task ChooseOpponentAsync_ShouldKeepChoice_UntilNextGame()
    {
        _client.Game = LaneGame(LaneRole.Mid);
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
        _client.Game = LaneGame(null);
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
        _client.Game = LaneGame(LaneRole.Mid);
        await GetValueAsync();

        Result<LiveGameDto> notAnEnemy = await _service.ChooseOpponentAsync(new ChooseOpponentRequestDto { ChampionId = "Jinx" }, CancellationToken.None);

        Assert.Equal(LiveGameErrors.NotInGame, withoutGame.Error);
        Assert.Equal(LiveGameErrors.UnknownOpponent, notAnEnemy.Error);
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
        _client.Game = Game(mode, "Zephyr#EUW");
        await GetValueAsync();
        _client.Game = null;
        _time.Advance(TimeSpan.FromMinutes(1));
    }

    private static LiveClientGameDto Game(string mode, string? riotId)
    {
        LiveClientGameDto game = new LiveClientGameDto { GameMode = mode, ActiveRiotId = riotId, GameTimeSeconds = 30 };
        game.Players.Add(new LiveClientPlayerDto { RiotId = "Zephyr#EUW", ChampionId = "Ahri", Team = "ORDER" });
        game.Players.Add(new LiveClientPlayerDto { RiotId = "Nova#EUW", ChampionId = "Lux", Team = "CHAOS" });
        return game;
    }

    private async Task<LiveGameDto> GetValueAsync()
    {
        Result<LiveGameDto> result = await _service.GetAsync(CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
