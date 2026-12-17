using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Infrastructure.Riot;
using RecallStats.Infrastructure.Tests.Fakes;

namespace RecallStats.Infrastructure.Tests.Riot;

/// <summary>Tests de la lecture des réponses de Riot par <see cref="RiotStatsClient"/>.</summary>
public class RiotStatsClientTests
{
    private const string SwappedMatch = """
        { "info": { "queueId": 420, "gameCreation": 1, "gameEndTimestamp": 1765400000000, "participants": [
          { "puuid": "moi", "teamId": 100, "win": true, "teamPosition": "MIDDLE", "individualPosition": "TOP", "championName": "Ahri" },
          { "puuid": "allie", "teamId": 100, "win": true, "teamPosition": "TOP", "championName": "Garen" },
          { "puuid": "e1", "teamId": 200, "win": false, "teamPosition": "TOP", "championName": "Darius" },
          { "puuid": "e2", "teamId": 200, "win": false, "teamPosition": "MIDDLE", "championName": "Zed" } ] } }
        """;

    /// <summary>Le rôle est celui joué après échange, et l'adversaire est l'ennemi du même rôle.</summary>
    [Fact]
    public async Task GetMatchAsync_ShouldReadPlayedRoleAndLaneOpponent()
    {
        RiotStatsClient client = Client(_ => SwappedMatch);

        RiotMatchDto? match = await client.GetMatchAsync("EUW1_1", "moi", "EUW", CancellationToken.None);

        Assert.Equal(LaneRole.Mid, match?.Role);
        Assert.Equal("Zed", match?.OpponentChampionName);
        Assert.Equal(MatchQueue.SoloDuo, match?.Queue);
    }

    /// <summary>Le détail additionne sbires et monstres, calcule la part des kills de l'équipe et ignore les emplacements vides.</summary>
    [Fact]
    public async Task GetMatchAsync_ShouldReadDetails()
    {
        RiotStatsClient client = Client(_ => """
            { "info": { "queueId": 420, "gameCreation": 1, "gameEndTimestamp": 1765400000000, "gameDuration": 1764, "participants": [
              { "puuid": "e1", "teamId": 100, "teamPosition": "TOP", "championName": "Teemo", "kills": 40 },
              { "puuid": "moi", "teamId": 200, "teamPosition": "TOP", "championName": "Mordekaiser", "kills": 9, "deaths": 7, "assists": 2,
                "totalMinionsKilled": 210, "neutralMinionsKilled": 4, "item0": 3146, "item1": 0, "item2": 3111, "item6": 3340, "summoner1Id": 14, "summoner2Id": 4,
                "perks": { "styles": [ { "selections": [ { "perk": 8010 }, { "perk": 9111 } ] }, { "selections": [ { "perk": 8473 } ] } ] } },
              { "puuid": "allie", "teamId": 200, "teamPosition": "JUNGLE", "championName": "Kayn", "kills": 22 } ] } }
            """);

        MatchDetails? details = (await client.GetMatchAsync("EUW1_1", "moi", "EUW", CancellationToken.None))?.Details;

        Assert.NotNull(details);
        Assert.Equal((9, 7, 2, 214, 35, 1764), (details.Kills, details.Deaths, details.Assists, details.CreepScore, details.KillParticipation, details.DurationSeconds));
        Assert.Equal(new[] { 3146, 3111, 3340 }, details.ItemIds);
        Assert.Equal(8010, details.KeystoneId);
        Assert.Equal(new[] { 14, 4 }, details.SummonerSpellIds);
        Assert.Equal(new[] { "Teemo" }, details.BlueTeam);
        Assert.Equal(new[] { "Mordekaiser", "Kayn" }, details.RedTeam);
    }

    /// <summary>Les chiffres et les objets de l'adversaire de lane sont gardés avec les miens.</summary>
    [Fact]
    public async Task GetMatchAsync_ShouldReadLaneOpponentDetails()
    {
        RiotStatsClient client = Client(_ => """
            { "info": { "queueId": 420, "gameCreation": 1, "gameEndTimestamp": 1765400000000, "gameDuration": 1764, "participants": [
              { "puuid": "e1", "teamId": 100, "teamPosition": "TOP", "championName": "Jax", "kills": 3, "deaths": 7, "assists": 2,
                "totalMinionsKilled": 180, "neutralMinionsKilled": 5, "item0": 3078, "item1": 0, "item2": 3047, "item6": 3340 },
              { "puuid": "e2", "teamId": 100, "teamPosition": "JUNGLE", "championName": "Kayn", "kills": 22 },
              { "puuid": "moi", "teamId": 200, "teamPosition": "TOP", "championName": "Mordekaiser", "kills": 8 } ] } }
            """);

        OpponentDetails? opponent = (await client.GetMatchAsync("EUW1_1", "moi", "EUW", CancellationToken.None))?.Details?.Opponent;

        Assert.NotNull(opponent);
        Assert.Equal((3, 7, 2, 185), (opponent.Kills, opponent.Deaths, opponent.Assists, opponent.CreepScore));
        Assert.Equal(new[] { 3078, 3047, 3340 }, opponent.ItemIds);
    }

    /// <summary>Une partie d'un mode non pris en charge (ARAM) est écartée.</summary>
    [Fact]
    public async Task GetMatchAsync_ShouldReturnNull_WhenModeIsNotSupported()
    {
        RiotStatsClient client = Client(_ => SwappedMatch.Replace("420", "450"));

        RiotMatchDto? match = await client.GetMatchAsync("EUW1_1", "moi", "EUW", CancellationToken.None);

        Assert.Null(match);
    }

    /// <summary>Les normales regroupent plusieurs files Riot, remises dans l'ordre de la plus récente à la plus ancienne.</summary>
    [Fact]
    public async Task GetMatchIdsAsync_ShouldMergeNormalQueues_MostRecentFirst()
    {
        RiotStatsClient client = Client(uri => uri.Query.Contains("queue=400") ? """["EUW1_90","EUW1_10"]""" : uri.Query.Contains("queue=480") ? """["EUW1_100"]""" : "[]");

        IReadOnlyList<string> ids = await client.GetMatchIdsAsync("moi", "EUW", MatchQueue.Normal, DateTimeOffset.UnixEpoch, DateTimeOffset.UtcNow, CancellationToken.None);

        Assert.Equal(new[] { "EUW1_100", "EUW1_90", "EUW1_10" }, ids);
    }

    /// <summary>Seuls les achats du joueur sont lus ; annuler une vente (beforeId à 0) n'annule aucun achat.</summary>
    [Fact]
    public async Task GetItemEventsAsync_ShouldReadPurchasesAndUndos_OfThePlayer()
    {
        RiotStatsClient client = Client(uri => uri.AbsolutePath.EndsWith("/EUW1_1/timeline") ? """
            { "info": { "participants": [ { "participantId": 1, "puuid": "autre" }, { "participantId": 2, "puuid": "moi" } ], "frames": [
              { "events": [ { "type": "ITEM_PURCHASED", "participantId": 2, "itemId": 3118, "timestamp": 1 }, { "type": "ITEM_PURCHASED", "participantId": 1, "itemId": 3089 } ] },
              { "events": [ { "type": "ITEM_UNDO", "participantId": 2, "beforeId": 3118, "afterId": 0 }, { "type": "ITEM_UNDO", "participantId": 2, "beforeId": 0, "afterId": 1056 },
                            { "type": "ITEM_SOLD", "participantId": 2, "itemId": 1056 }, { "type": "ITEM_PURCHASED", "participantId": 2, "itemId": 4645 } ] } ] } }
            """ : null);

        IReadOnlyList<RiotItemEventDto> events = await client.GetItemEventsAsync("EUW1_1", "moi", "EUW", CancellationToken.None);

        Assert.Equal(new[] { (3118, false), (3118, true), (4645, false) }, events.Select(e => (e.ItemId, e.IsUndo)));
    }

    /// <summary>Le duel garde le niveau et les CS des deux joueurs, et seuls les kills entre eux ; un kill sans aide est un un contre un.</summary>
    [Fact]
    public async Task GetLaneDuelAsync_ShouldReadFramesAndKillsBetweenBothPlayers()
    {
        RiotStatsClient client = Client(uri => uri.AbsolutePath.EndsWith("/timeline") ? """
            { "info": { "participants": [ { "participantId": 1, "puuid": "moi" }, { "participantId": 3, "puuid": "e2" }, { "participantId": 4, "puuid": "e1" } ], "frames": [
              { "timestamp": 0, "participantFrames": { "1": { "level": 1, "minionsKilled": 0, "jungleMinionsKilled": 0 }, "3": { "level": 1, "minionsKilled": 0 } }, "events": [] },
              { "timestamp": 60012, "participantFrames": { "1": { "level": 2, "minionsKilled": 7, "jungleMinionsKilled": 1 }, "3": { "level": 2, "minionsKilled": 5 } }, "events": [
                { "type": "CHAMPION_KILL", "timestamp": 75000, "killerId": 1, "victimId": 3 },
                { "type": "CHAMPION_KILL", "timestamp": 90000, "killerId": 3, "victimId": 1, "assistingParticipantIds": [4] },
                { "type": "CHAMPION_KILL", "timestamp": 95000, "killerId": 4, "victimId": 1 } ] } ] } }
            """ : SwappedMatch);

        LaneDuelDto? duel = await client.GetLaneDuelAsync("EUW1_1", "moi", "Zed", "EUW", CancellationToken.None);

        Assert.Equal(new[] { (0, 1, 0, 0), (1, 2, 8, 5) }, duel!.Frames.Select(f => (f.Minute, f.PlayerLevel, f.PlayerCreepScore, f.OpponentCreepScore)));
        Assert.Equal(new[] { (75, true, true), (90, false, false) }, duel.Kills.Select(k => (k.AtSeconds, k.ByPlayer, k.IsSolo)));
    }

    private static RiotStatsClient Client(Func<Uri, string?> respond) => new RiotStatsClient(new HttpClient(new StubHttpHandler(respond)));
}
