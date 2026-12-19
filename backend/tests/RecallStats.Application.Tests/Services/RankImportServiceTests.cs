using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de l'import d'un historique de rang.</summary>
public class RankImportServiceTests
{
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeRequestedPlayer _accounts;
    private readonly FakeRankSnapshotRepository _snapshots;
    private readonly RankImportService _service;

    /// <summary>Prépare un service neuf, sur un historique vide.</summary>
    public RankImportServiceTests()
    {
        _accounts = new FakeRequestedPlayer();
        _accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _snapshots = new FakeRankSnapshotRepository();
        _service = new RankImportService(_accounts, _snapshots, new PlayerStatsRefreshLock(), new FakeTimeProvider(Now));
    }

    /// <summary>Sans compte affiché, rien n'est importé.</summary>
    [Fact]
    public async Task ImportAsync_ShouldFail_WhenNoAccountIsTracked()
    {
        _accounts.Account = null;

        Result<RankImportResultDto> result = await _service.ImportAsync(Request(Point(1, "GOLD")), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    /// <summary>Un palier inconnu fait refuser tout l'historique.</summary>
    [Fact]
    public async Task ImportAsync_ShouldAddNothing_WhenATierIsUnknown()
    {
        Result<RankImportResultDto> result = await _service.ImportAsync(Request(Point(1, "GOLD"), Point(2, "WOOD")), CancellationToken.None);

        Assert.Equal(RankImportErrors.UnknownRank, result.Error);
        Assert.Empty(_snapshots.Snapshots);
    }

    /// <summary>Un rang daté du futur ou en double n'est pas ajouté.</summary>
    [Fact]
    public async Task ImportAsync_ShouldIgnoreFutureAndDuplicatePoints_WhenHistoryIsEmpty()
    {
        Result<RankImportResultDto> result = await _service.ImportAsync(Request(Point(1, "GOLD"), Point(1, "GOLD"), Point(-1, "GOLD")), CancellationToken.None);

        Assert.Equal(1, result.Value.Added);
        Assert.Equal(2, result.Value.Ignored);
    }

    private static RankImportRequestDto Request(params ImportedRankDto[] points) => new RankImportRequestDto { Points = points.ToList() };

    private static ImportedRankDto Point(int daysAgo, string tier) =>
        new ImportedRankDto { Tier = tier, Division = "II", LeaguePoints = 10, RecordedAt = Now.AddDays(-daysAgo) };
}
