using Microsoft.Extensions.Logging.Abstractions;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;
using RecallStats.Infrastructure.LiveClient;
using RecallStats.Infrastructure.Tests.Fakes;

namespace RecallStats.Infrastructure.Tests.LiveClient;

/// <summary>Tests de la lecture de l'API locale du jeu par <see cref="LocalLiveClient"/>.</summary>
public class LocalLiveClientTests
{
    /// <summary>Le champion est lu par son identifiant stable, et non par son nom traduit.</summary>
    [Fact]
    public async Task GetGameAsync_ShouldReadStableChampionIdAndRole()
    {
        LocalLiveClient client = Client("""
            { "activePlayer": { "riotId": "Zephyr#EUW" },
              "allPlayers": [ { "riotId": "Zephyr#EUW", "championName": "Maître Yi", "rawChampionName": "game_character_displayname_MasterYi", "team": "ORDER", "position": "JUNGLE" } ],
              "gameData": { "gameMode": "CLASSIC", "gameTime": 61.5 } }
            """);

        LiveClientGameDto? game = await client.GetGameAsync(CancellationToken.None);

        Assert.Equal("Zephyr#EUW", game?.ActiveRiotId);
        LiveClientPlayerDto player = Assert.Single(game?.Players ?? new List<LiveClientPlayerDto>());
        Assert.Equal("MasterYi", player.ChampionId);
        Assert.Equal(LaneRole.Jungle, player.Role);
    }

    /// <summary>En spectateur, le jeu renvoie une erreur à la place du joueur : il n'y a pas de joueur actif.</summary>
    [Fact]
    public async Task GetGameAsync_ShouldHaveNoActivePlayer_WhenSpectating()
    {
        LocalLiveClient client = Client("""{ "activePlayer": { "error": "Spectator mode" }, "allPlayers": [], "gameData": { "gameMode": "CLASSIC" } }""");

        LiveClientGameDto? game = await client.GetGameAsync(CancellationToken.None);

        Assert.Null(game?.ActiveRiotId);
    }

    /// <summary>Pendant le chargement, le jeu répond par une erreur : aucune partie n'est annoncée.</summary>
    [Fact]
    public async Task GetGameAsync_ShouldReturnNull_WhenGameIsLoading()
    {
        LiveClientGameDto? game = await Client(null).GetGameAsync(CancellationToken.None);

        Assert.Null(game);
    }

    private static LocalLiveClient Client(string? json)
    {
        HttpClient http = new HttpClient(new StubHttpHandler(_ => json)) { BaseAddress = new Uri(LocalLiveClient.BaseAddress) };
        return new LocalLiveClient(http, NullLogger<LocalLiveClient>.Instance);
    }
}
