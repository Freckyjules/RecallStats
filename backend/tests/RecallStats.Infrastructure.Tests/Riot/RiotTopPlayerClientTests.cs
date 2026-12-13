using RecallStats.Application.Dtos;
using RecallStats.Infrastructure.Riot;
using RecallStats.Infrastructure.Tests.Fakes;

namespace RecallStats.Infrastructure.Tests.Riot;

/// <summary>Tests de la lecture des meilleurs joueurs par <see cref="RiotTopPlayerClient"/>.</summary>
public class RiotTopPlayerClientTests
{
    /// <summary>Les trois paliers sont réunis, sans compter deux fois un joueur promu entre deux appels.</summary>
    [Fact]
    public async Task GetTopPlayersAsync_ShouldMergeLeagues_WithoutDuplicates()
    {
        RiotTopPlayerClient client = Client(uri => uri.AbsolutePath.Contains("challenger")
            ? """{ "entries": [ { "puuid": "a", "leaguePoints": 2400 } ] }"""
            : uri.AbsolutePath.Contains("grandmaster") ? """{ "entries": [ { "puuid": "a", "leaguePoints": 2300 }, { "puuid": "b", "leaguePoints": 1700 } ] }"""
            : """{ "entries": [ { "puuid": "c", "leaguePoints": 500 } ] }""");

        IReadOnlyList<RiotTopPlayerDto> players = await client.GetTopPlayersAsync("KR", CancellationToken.None);

        Assert.Equal(new[] { ("a", 2400), ("b", 1700), ("c", 500) }, players.Select(p => (p.Puuid, p.LeaguePoints)));
    }

    /// <summary>Les joueurs Diamant I sont lus à la page demandée.</summary>
    [Fact]
    public async Task GetDiamondPlayersAsync_ShouldReadRequestedPage()
    {
        RiotTopPlayerClient client = Client(uri => uri.PathAndQuery == "/lol/league/v4/entries/RANKED_SOLO_5x5/DIAMOND/I?page=2" ? """[ { "puuid": "d", "leaguePoints": 75 } ]""" : "[]");

        IReadOnlyList<RiotTopPlayerDto> second = await client.GetDiamondPlayersAsync("EUW", 2, CancellationToken.None);
        IReadOnlyList<RiotTopPlayerDto> last = await client.GetDiamondPlayersAsync("EUW", 3, CancellationToken.None);

        Assert.Equal(("d", 75), (Assert.Single(second).Puuid, second[0].LeaguePoints));
        Assert.Empty(last);
    }

    /// <summary>Le numéro du champion et sa dernière partie sont lus.</summary>
    [Fact]
    public async Task GetMostPlayedChampionsAsync_ShouldReadChampionAndLastGame()
    {
        RiotTopPlayerClient client = Client(uri => uri.PathAndQuery.EndsWith("/by-puuid/a/top?count=3") ? """[ { "championId": 82, "championPoints": 5, "lastPlayTime": 1765400000000 } ]""" : null);

        RiotChampionMasteryDto champion = Assert.Single(await client.GetMostPlayedChampionsAsync("a", "EUW", 3, CancellationToken.None));

        Assert.Equal(82, champion.ChampionKey);
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1765400000000), champion.LastPlayedAt);
    }

    private static RiotTopPlayerClient Client(Func<Uri, string?> respond) => new RiotTopPlayerClient(new HttpClient(new StubHttpHandler(respond)));
}
