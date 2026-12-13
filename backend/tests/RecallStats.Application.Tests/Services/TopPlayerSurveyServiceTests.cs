using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TopPlayers;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests du recensement des meilleurs joueurs par <see cref="TopPlayerSurveyService"/>.</summary>
public class TopPlayerSurveyServiceTests
{
    private const int Ahri = 103;
    private const int Garen = 86;

    private readonly FakeTopPlayerRepository _players;
    private readonly FakeRiotTopPlayerClient _riot;
    private readonly FakeRiotCallBudget _budget;
    private readonly FakeTimeProvider _time;
    private readonly TopPlayerSurveyService _service;

    /// <summary>Prépare un service neuf, sans joueur connu.</summary>
    public TopPlayerSurveyServiceTests()
    {
        _players = new FakeTopPlayerRepository();
        _riot = new FakeRiotTopPlayerClient();
        _budget = new FakeRiotCallBudget();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero));
        _service = new TopPlayerSurveyService(new TopPlayerSearches(), _players, new FakeTopPlayerMatchRepository(), _riot, _budget, new FakePatchCatalog(), _time);
    }

    /// <summary>Le classement est lu d'abord, puis les champions ; ensuite il n'y a plus rien à faire avant le lendemain.</summary>
    [Fact]
    public async Task SurveyNextAsync_ShouldReadLadderThenChampions_AndStop()
    {
        AddPlayer("a", (Ahri, 1));

        bool first = await SurveyAsync();
        bool second = await SurveyAsync();
        bool third = await SurveyAsync();

        Assert.Equal((true, true, false), (first, second, third));
        Assert.Equal(new[] { "classement", "champions:a" }, _riot.Calls);
        Assert.Equal(Ahri, Assert.Single(_players.Players[0].SpecialtyKeys));
    }

    /// <summary>Un champion délaissé n'a aucune partie récente à donner : il n'est pas retenu.</summary>
    [Fact]
    public async Task SurveyNextAsync_ShouldIgnoreChampion_WhenItIsNoLongerPlayed()
    {
        AddPlayer("a", (Garen, 200), (Ahri, 3));
        await SurveyAsync();

        await SurveyAsync();

        Assert.Equal(Ahri, Assert.Single(_players.Players[0].SpecialtyKeys));
    }

    /// <summary>Une panne en cours de route garde ce qui est déjà lu.</summary>
    [Fact]
    public async Task SurveyNextAsync_ShouldKeepReadPlayers_WhenRiotFailsMidway()
    {
        AddPlayer("a", (Ahri, 1));
        AddPlayer("b", (Ahri, 1));
        await SurveyAsync();
        _riot.FailingCall = "champions:b";

        await Assert.ThrowsAsync<ExternalServiceUnavailableException>(SurveyAsync);

        Assert.NotNull(_players.Players[0].SurveyedAt);
        Assert.Null(_players.Players[1].SurveyedAt);
    }

    /// <summary>Sans appel disponible, rien n'est demandé à Riot.</summary>
    [Fact]
    public async Task SurveyNextAsync_ShouldNotCallRiot_WhenBudgetIsSpent()
    {
        _budget.HasRoom = false;

        bool hasWorked = await SurveyAsync();

        Assert.False(hasWorked);
        Assert.Empty(_riot.Calls);
    }

    /// <summary>Le classement est relu chaque jour.</summary>
    [Fact]
    public async Task SurveyNextAsync_ShouldReadLadderAgain_AfterOneDay()
    {
        AddPlayer("a", (Ahri, 1));
        await SurveyAsync();
        await SurveyAsync();
        _time.Advance(TimeSpan.FromDays(1));

        await SurveyAsync();

        Assert.Equal("classement", _riot.Calls[^1]);
    }

    /// <summary>Un classement vide, au début d'une saison, n'efface pas les joueurs connus et n'est pas redemandé en boucle.</summary>
    [Fact]
    public async Task SurveyNextAsync_ShouldKeepPlayersAndWait_WhenLadderIsEmpty()
    {
        AddPlayer("a", (Ahri, 1));
        await SurveyAsync();
        await SurveyAsync();
        _riot.Champions.Clear();
        _riot.Calls.Clear();
        _time.Advance(TimeSpan.FromDays(1));

        await SurveyAsync();
        bool hasWorked = await SurveyAsync();

        Assert.False(hasWorked);
        Assert.Equal("classement", Assert.Single(_riot.Calls));
        Assert.Single(_players.Players);
    }

    private void AddPlayer(string puuid, params (int Key, int DaysAgo)[] champions)
    {
        _riot.Champions[puuid] = champions
            .Select(c => new RiotChampionMasteryDto { ChampionKey = c.Key, LastPlayedAt = _time.GetUtcNow().AddDays(-c.DaysAgo) })
            .ToList();
    }

    private async Task<bool> SurveyAsync() => await _service.SurveyNextAsync("EUW", CancellationToken.None);
}
