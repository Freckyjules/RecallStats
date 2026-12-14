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

/// <summary>Tests des statistiques par rôle de <see cref="RoleStatsService"/>.</summary>
public class RoleStatsServiceTests
{
    private readonly FakePlayedMatchRepository _matches;
    private readonly RoleStatsService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, saison commencée le 08/01/2026.</summary>
    public RoleStatsServiceTests()
    {
        FakeRequestedPlayer accounts = new FakeRequestedPlayer();
        accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _matches = new FakePlayedMatchRepository();
        FakeTimeProvider time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new RoleStatsService(accounts, _matches, Options.Create(new SeasonOptions { Start = new DateOnly(2026, 1, 8) }), time);
    }

    /// <summary>Les cinq rôles sont renvoyés dans l'ordre de la carte, même sans partie.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnFiveRolesInMapOrder_WhenNothingWasPlayed()
    {
        RoleStatsDto stats = await GetValueAsync(new RoleStatsQueryDto());

        Assert.Equal(new[] { "Top", "Jungle", "Mid", "ADC", "Support" }, stats.Roles.Select(r => r.RoleLabel));
        Assert.All(stats.Roles, r => Assert.Equal(0, r.Games));
    }

    /// <summary>Seules les parties du type et de la période choisis comptent, sans les remakes ni les rôles inconnus.</summary>
    [Fact]
    public async Task GetAsync_ShouldIgnoreRemakesOtherQueuesAndOldGames()
    {
        Add(LaneRole.Mid, true, daysAgo: 1);
        Add(LaneRole.Mid, false, daysAgo: 2);
        Add(LaneRole.Mid, true, daysAgo: 2, isRemake: true);
        Add(LaneRole.Mid, true, daysAgo: 2, queue: MatchQueue.Flex);
        Add(LaneRole.Mid, true, daysAgo: 400);
        Add(null, true, daysAgo: 1);

        RoleStatsDto stats = await GetValueAsync(new RoleStatsQueryDto { Queue = MatchQueue.SoloDuo });

        RoleStatsRowDto mid = stats.Roles.Single(r => r.Role == LaneRole.Mid);
        Assert.Equal(2, mid.Games);
        Assert.Equal(50.0, mid.WinRate);
        Assert.Equal(2, stats.Roles.Sum(r => r.Games));
    }

    /// <summary>Sans type choisi, les parties de tous les types comptent ensemble, toujours sans les remakes.</summary>
    [Fact]
    public async Task GetAsync_ShouldCountEveryQueue_WhenNoQueueIsChosen()
    {
        Add(LaneRole.Mid, true, daysAgo: 1);
        Add(LaneRole.Mid, false, daysAgo: 1, queue: MatchQueue.Flex);
        Add(LaneRole.Mid, true, daysAgo: 1, queue: MatchQueue.Normal);
        Add(LaneRole.Mid, true, daysAgo: 1, queue: MatchQueue.Normal, isRemake: true);

        RoleStatsDto stats = await GetValueAsync(new RoleStatsQueryDto());

        Assert.Equal(3, stats.Roles.Single(r => r.Role == LaneRole.Mid).Games);
        Assert.Null(stats.Queue);
    }

    private void Add(LaneRole? role, bool win, int daysAgo, MatchQueue queue = MatchQueue.SoloDuo, bool isRemake = false)
    {
        _matches.Matches.Add(new PlayedMatch
        {
            MatchId = $"EUW1_{_matches.Matches.Count}",
            Puuid = "puuid",
            Queue = queue,
            Role = role,
            Win = win,
            IsRemake = isRemake,
            GameEndAt = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero).AddDays(-daysAgo)
        });
    }

    private async Task<RoleStatsDto> GetValueAsync(RoleStatsQueryDto query)
    {
        Result<RoleStatsDto> result = await _service.GetAsync(query, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
