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
        FakeTrackedAccountRepository accounts = new FakeTrackedAccountRepository();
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
}
