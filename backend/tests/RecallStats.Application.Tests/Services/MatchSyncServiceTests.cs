using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la lecture progressive des parties de <see cref="MatchSyncService"/>.</summary>
public class MatchSyncServiceTests
{
    private readonly FakePlayedMatchRepository _matches;
    private readonly FakeRiotStatsClient _riot;
    private readonly FakeTimeProvider _time;
    private readonly MatchSyncService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, aucune partie en local.</summary>
    public MatchSyncServiceTests()
    {
        FakeRequestedPlayer accounts = new FakeRequestedPlayer();
        accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _matches = new FakePlayedMatchRepository();
        _riot = new FakeRiotStatsClient();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new MatchSyncService(accounts, _matches, _riot, new SeasonMatchIndex(), Options.Create(new SeasonOptions { Start = new DateOnly(2026, 1, 8) }), _time);
    }

    /// <summary>Chaque appel lit un paquet, les parties les plus récentes d'abord, et annonce le reste.</summary>
    [Fact]
    public async Task SyncNextAsync_ShouldReadOneChunk_StartingWithMostRecent()
    {
        AddRiotMatches(MatchSyncService.ChunkSize + 3, MatchQueue.SoloDuo);

        MatchSyncDto progress = await SyncAsync();

        Assert.Equal(MatchSyncService.ChunkSize + 3, progress.Total);
        Assert.Equal(3, progress.Pending);
        Assert.Contains(_matches.Matches, m => m.MatchId == "SoloDuo_0");
    }

    /// <summary>Les appels suivants terminent la lecture sans relire une partie connue.</summary>
    [Fact]
    public async Task SyncNextAsync_ShouldFinishWithoutReadingTwice_WhenCalledAgain()
    {
        AddRiotMatches(MatchSyncService.ChunkSize, MatchQueue.SoloDuo);
        AddRiotMatches(2, MatchQueue.Normal);
        await SyncAsync();

        MatchSyncDto progress = await SyncAsync();

        Assert.Equal(0, progress.Pending);
        Assert.Equal(MatchSyncService.ChunkSize + 2, _riot.MatchReadCount);
    }

    /// <summary>Une partie jouée après la première demande est trouvée au passage suivant.</summary>
    [Fact]
    public async Task SyncNextAsync_ShouldFindNewGame_AfterRelistDelay()
    {
        AddRiotMatches(1, MatchQueue.SoloDuo);
        await SyncAsync();
        _time.Advance(TimeSpan.FromMinutes(40));
        _riot.Matches.Add(new RiotMatchDto { MatchId = "nouvelle", Queue = MatchQueue.SoloDuo, GameEndAt = _time.GetUtcNow().AddMinutes(-1) });

        MatchSyncDto progress = await SyncAsync();

        Assert.Equal(2, progress.Total);
        Assert.Contains(_matches.Matches, m => m.MatchId == "nouvelle");
    }

    private void AddRiotMatches(int count, MatchQueue queue)
    {
        for (int i = 0; i < count; i++)
        {
            _riot.Matches.Add(new RiotMatchDto { MatchId = $"{queue}_{i}", Queue = queue, GameEndAt = _time.GetUtcNow().AddDays(-1 - i) });
        }
    }

    private async Task<MatchSyncDto> SyncAsync()
    {
        Result<MatchSyncDto> result = await _service.SyncNextAsync(CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    /// <summary>Les objets passent après les parties, dans la même limite d'appels ; ni remake, ni partie sans adversaire, ni seconde lecture.</summary>
    [Fact]
    public async Task SyncNextAsync_ShouldReadItemsOnce_AfterMatches()
    {
        for (int i = 0; i < MatchSyncService.ChunkSize; i++)
        {
            AddLaneMatch($"lane_{i}", false);
        }

        AddLaneMatch("remake", true);
        AddRiotMatches(1, MatchQueue.Flex);

        MatchSyncDto first = await SyncAsync();
        MatchSyncDto second = await SyncAsync();
        MatchSyncDto third = await SyncAsync();
        await SyncAsync();

        Assert.Equal(2, first.Pending);
        Assert.Equal(MatchSyncService.ChunkSize + 2, first.Total);
        Assert.Equal((MatchSyncService.ChunkSize, 2), (second.ItemsTotal, second.ItemsPending));
        Assert.Equal(0, third.ItemsPending);
        Assert.Equal(MatchSyncService.ChunkSize, _riot.ItemsReadCount);
        Assert.Equal(new List<int> { 3118 }, _matches.Matches.Single(m => m.MatchId == "lane_0").PurchasedItems);
    }

    /// <summary>Une fois les objets lus, l'écart de CS à 15 min est relu pour les anciennes parties de lane, une seule fois.</summary>
    [Fact]
    public async Task SyncNextAsync_ShouldReadLaneGapOnce_AfterItems()
    {
        AddLaneMatch("lane_0", false);
        AddLaneMatch("remake", true);

        await SyncAsync();
        await SyncAsync();

        PlayedMatch lane = _matches.Matches.Single(m => m.MatchId == "lane_0");
        Assert.True(lane.IsLaneGapRead);
        Assert.Null(lane.CreepScoreGapAt15);
        Assert.False(_matches.Matches.Single(m => m.MatchId == "remake").IsLaneGapRead);
    }

    private void AddLaneMatch(string id, bool isRemake)
    {
        _riot.Matches.Add(new RiotMatchDto
        {
            MatchId = id,
            Queue = MatchQueue.SoloDuo,
            GameEndAt = _time.GetUtcNow().AddHours(-1 - _riot.Matches.Count),
            IsRemake = isRemake,
            Role = LaneRole.Mid,
            ChampionName = "Ahri",
            OpponentChampionName = "Zed"
        });
    }
}
