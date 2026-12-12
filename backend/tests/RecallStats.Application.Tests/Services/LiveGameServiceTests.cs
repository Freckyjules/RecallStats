using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la détection de la partie en cours par <see cref="LiveGameService"/>.</summary>
public class LiveGameServiceTests
{
    private readonly FakeLiveClient _client;
    private readonly FakeTimeProvider _time;
    private readonly LiveGameService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, le jeu est fermé.</summary>
    public LiveGameServiceTests()
    {
        FakeTrackedAccountRepository accounts = new FakeTrackedAccountRepository();
        accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _client = new FakeLiveClient();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new LiveGameService(accounts, _client, new FakeChampionCatalog(), new LiveGameTracker(), _time);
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
