using Microsoft.Extensions.Logging.Abstractions;
using RecallStats.Application.Dtos;
using RecallStats.Infrastructure.Riot;
using RecallStats.Infrastructure.Tests.Fakes;

namespace RecallStats.Infrastructure.Tests.Riot;

/// <summary>Tests de la lecture du profil d'invocateur par <see cref="RiotAccountClient"/>.</summary>
public class RiotAccountClientTests
{
    /// <summary>L'icône et le niveau sont lus sur le serveur du joueur.</summary>
    [Fact]
    public async Task GetSummonerAsync_ShouldReadIconAndLevel()
    {
        RiotAccountClient client = Client(uri => uri.Host.StartsWith("euw1", StringComparison.Ordinal)
            ? """{ "puuid": "moi", "profileIconId": 4568, "revisionDate": 1765400000000, "summonerLevel": 412 }"""
            : null);

        RiotSummonerDto? summoner = await client.GetSummonerAsync("moi", "EUW", CancellationToken.None);

        Assert.Equal(4568, summoner?.ProfileIconId);
        Assert.Equal(412, summoner?.SummonerLevel);
    }

    /// <summary>Un joueur inconnu sur ce serveur n'a pas de profil, sans que ce soit une panne.</summary>
    [Fact]
    public async Task GetSummonerAsync_ShouldReturnNull_WhenPlayerIsUnknown()
    {
        RiotAccountClient client = Client(_ => null);

        RiotSummonerDto? summoner = await client.GetSummonerAsync("inconnu", "EUW", CancellationToken.None);

        Assert.Null(summoner);
    }

    private static RiotAccountClient Client(Func<Uri, string?> respond)
    {
        return new RiotAccountClient(new HttpClient(new StubHttpHandler(respond)), NullLogger<RiotAccountClient>.Instance);
    }
}
