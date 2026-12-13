using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la recherche des parties par <see cref="TopPlayerSearchService"/>.</summary>
public class TopPlayerSearchServiceTests
{
    private const int Ahri = 103;

    private readonly FakeTopPlayerRepository _players;
    private readonly FakeTopPlayerMatchRepository _matches;
    private readonly FakeTopPlayerSearchRepository _savedSearches;
    private readonly FakeRiotTopPlayerClient _riot;
    private readonly FakeRiotCallBudget _budget;
    private readonly FakeTimeProvider _time;
    private readonly TopPlayerSearches _searches;
    private readonly TopPlayerSearchService _service;

    /// <summary>Prépare un service neuf : « Ahri vs Zed » en Mid est demandé.</summary>
    public TopPlayerSearchServiceTests()
    {
        _players = new FakeTopPlayerRepository();
        _matches = new FakeTopPlayerMatchRepository();
        _savedSearches = new FakeTopPlayerSearchRepository();
        _riot = new FakeRiotTopPlayerClient();
        _budget = new FakeRiotCallBudget();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero));
        _searches = new TopPlayerSearches();
        _service = NewService(_searches);
        Request("Zed");
    }

    /// <summary>Les objets d'une partie trouvée sont lus avant la partie suivante ; ceux des autres matchups ne le sont pas.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldReadItems_OnlyForTheRequestedMatchup()
    {
        AddPlayer("a", Match("1", "Zed"), Match("2", "Garen"));

        await SearchAllAsync();

        Assert.Equal(new[] { "liste:a", "partie:1", "objets:1", "partie:2" }, _riot.Calls);
    }

    /// <summary>Un autre matchup du même champion se sert des parties déjà lues.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldReuseReadMatches_WhenAnotherOpponentIsRequested()
    {
        AddPlayer("a", Match("1", "Zed"), Match("2", "Garen"));
        await SearchAllAsync();
        _riot.Calls.Clear();
        Request("Garen");

        await SearchAllAsync();

        Assert.Equal("objets:2", Assert.Single(_riot.Calls));
    }

    /// <summary>Après un redémarrage, les parties déjà en base ne sont pas redemandées.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldNotReadAgain_AfterRestart()
    {
        AddPlayer("a", Match("1", "Zed"));
        await SearchAllAsync();
        _riot.Calls.Clear();
        TopPlayerSearches searches = new TopPlayerSearches();
        searches.Request("Ahri", Ahri, "Zed", LaneRole.Mid, _time.GetUtcNow());

        while (await NewService(searches).SearchNextAsync("EUW", CancellationToken.None))
        {
        }

        Assert.Equal("liste:a", Assert.Single(_riot.Calls));
    }

    /// <summary>Les parties sont triées de la plus récente à la plus ancienne : la première trop vieille arrête la lecture.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldStopReadingPlayer_WhenPatchIsTooOld()
    {
        AddPlayer("a", Match("1", "Zed"), Match("2", "Zed", "16.21"), Match("3", "Zed", "16.21"));

        await SearchAllAsync();

        Assert.DoesNotContain("partie:3", _riot.Calls);
        Assert.Equal("1", Assert.Single(_matches.Matches).MatchId);
    }

    /// <summary>Une partie que Riot n'a pas pu donner reste à lire, et la recherche est signalée en pause.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldRetryMatch_AfterRiotFailed()
    {
        AddPlayer("a", Match("1", "Zed"));
        await SearchAsync();
        _riot.FailingCall = "partie:1";

        bool hasWorked = await SearchAsync();
        bool wasPaused = _searches.IsPaused;
        _riot.FailingCall = null;
        await SearchAllAsync();

        Assert.False(hasWorked);
        Assert.True(wasPaused);
        Assert.False(_searches.IsPaused);
        Assert.NotNull(Assert.Single(_matches.Matches).PurchasedItems);
    }

    /// <summary>Dès qu'un joueur se révèle jouer un autre champion, on passe au suivant ; celui qui joue vraiment le champion est lu jusqu'au bout.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldReadMostPromisingPlayersFirst()
    {
        AddPlayer("a", Match("a1", "Garen", champion: "Lux"), Match("a2", "Garen", champion: "Lux"));
        AddPlayer("b", Match("b1", "Garen"), Match("b2", "Garen"), Match("b3", "Garen"));

        await SearchAllAsync();

        Assert.Equal(new[] { "liste:a", "partie:a1", "liste:b", "partie:b1", "partie:b2", "partie:b3", "partie:a2" }, _riot.Calls);
    }

    /// <summary>La recherche lit tout ce qui existe, sans s'arrêter à un nombre de parties.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldReadEveryGame()
    {
        AddPlayer("a", Enumerable.Range(0, 250).Select(i => Match($"{i}", "Zed")).ToArray());

        await SearchAllAsync();

        Assert.Equal(250, _matches.Matches.Count(m => m.PurchasedItems is not null));
    }

    /// <summary>Après un redémarrage, les recherches enregistrées reprennent sans qu'un écran les redemande.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldResumeSavedSearch_AfterRestart()
    {
        AddPlayer("a", Match("1", "Zed"));
        _savedSearches.Searches.Add(new TopPlayerSearch { ChampionId = "Ahri", ChampionKey = Ahri, OpponentId = "Zed", Role = LaneRole.Mid, RequestedAt = _time.GetUtcNow().AddDays(-3) });

        await NewService(new TopPlayerSearches()).SearchNextAsync("EUW", CancellationToken.None);

        Assert.Equal("liste:a", Assert.Single(_riot.Calls));
    }

    /// <summary>Le matchup affiché passe devant ; les autres avancent du moins fourni au plus fourni.</summary>
    [Fact]
    public void Pending_ShouldPutWatchedMatchupFirst_ThenFewestGames()
    {
        Request("Garen");
        Request("Lux");
        foreach (SearchedMatchup matchup in _searches.Pending("EUW", _time.GetUtcNow()))
        {
            matchup.Games = matchup.OpponentId switch { "Zed" => 40, "Garen" => 7, _ => 90 };
        }

        _time.Advance(TimeSpan.FromMinutes(10));
        Request("Lux");

        Assert.Equal(new[] { "Lux", "Garen", "Zed" }, _searches.Pending("EUW", _time.GetUtcNow()).Select(m => m.OpponentId));
    }

    /// <summary>Les derniers appels sont gardés pour le matchup affiché : un autre n'y touche pas, même pour lire des objets.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldKeepLastCalls_ForWatchedMatchups()
    {
        AddPlayer("a", Match("1", "Zed"));
        await SearchAsync();
        await SearchAsync();
        _riot.Calls.Clear();
        _time.Advance(TimeSpan.FromMinutes(10));
        _budget.CanSearch = false;

        await SearchAllAsync();

        Assert.Empty(_riot.Calls);
    }

    /// <summary>Sans appel disponible, rien n'est demandé à Riot.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldNotCallRiot_WhenBudgetIsSpent()
    {
        AddPlayer("a", Match("1", "Zed"));
        _budget.HasRoom = false;

        bool hasWorked = await SearchAsync();

        Assert.False(hasWorked);
        Assert.Empty(_riot.Calls);
    }

    /// <summary>Quand il ne reste que les appels gardés pour les objets, une partie déjà trouvée s'affiche et la recherche n'est pas déclarée finie.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldStillReadItems_WhenSearchMustWait()
    {
        AddPlayer("a", Match("1", "Garen"), Match("2", "Zed"));
        await SearchAsync();
        await SearchAsync();
        Request("Garen");
        _budget.CanSearch = false;

        await SearchAllAsync();

        Assert.Equal("objets:1", _riot.Calls[^1]);
        Assert.Equal(2, _searches.Pending("EUW", _time.GetUtcNow()).Count);
    }

    /// <summary>Une recherche oubliée depuis longtemps ne consomme plus d'appels.</summary>
    [Fact]
    public async Task SearchNextAsync_ShouldStop_WhenMatchupIsNoLongerRequested()
    {
        AddPlayer("a", Match("1", "Zed"));
        _time.Advance(TimeSpan.FromDays(31));

        await SearchAllAsync();

        Assert.Empty(_riot.Calls);
    }

    private static RiotMatchDto Match(string id, string opponent, string patch = "16.24", string champion = "Ahri")
    {
        return new RiotMatchDto { MatchId = id, Role = LaneRole.Mid, ChampionName = champion, OpponentChampionName = opponent, Patch = patch };
    }

    private TopPlayerSearchService NewService(TopPlayerSearches searches)
    {
        return new TopPlayerSearchService(searches, _players, _matches, _savedSearches, _riot, _budget, new FakePatchCatalog(), _time, NullLogger<TopPlayerSearchService>.Instance);
    }

    private void Request(string opponent) => _searches.Request("Ahri", Ahri, opponent, LaneRole.Mid, _time.GetUtcNow());

    private void AddPlayer(string puuid, params RiotMatchDto[] matches)
    {
        _players.Players.Add(new TopPlayer { Puuid = puuid, Region = "EUW", SurveyedAt = _time.GetUtcNow(), SpecialtyKeys = new List<int> { Ahri } });
        _riot.Matches[puuid] = matches.ToList();
    }

    private async Task<bool> SearchAsync() => await _service.SearchNextAsync("EUW", CancellationToken.None);

    private async Task SearchAllAsync()
    {
        while (await SearchAsync())
        {
        }
    }
}
