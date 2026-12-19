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

    /// <summary>Un nouvel import remplace le précédent sans toucher aux relevés de l'application.</summary>
    [Fact]
    public async Task ImportAsync_ShouldReplaceOnlyImportedSnapshots_WhenImportedAgain()
    {
        _snapshots.Snapshots.Add(new RankSnapshot { Puuid = "puuid", Tier = "GOLD", Division = "I", RecordedAt = Now });
        await _service.ImportAsync(Request(Point(10, "GOLD"), Point(9, "GOLD")), CancellationToken.None);

        await _service.ImportAsync(Request(Point(8, "SILVER")), CancellationToken.None);

        Assert.Equal(new[] { "GOLD", "SILVER" }, _snapshots.Snapshots.Select(s => s.Tier).Order());
    }

    /// <summary>De deux points collés, seul le second est le rang atteint.</summary>
    [Fact]
    public async Task ImportAsync_ShouldKeepTheSecondPoint_WhenTwoShareTheSameMoment()
    {
        ImportedRankDto before = Point(1, "SILVER");
        ImportedRankDto after = Point(1, "GOLD");
        after.RecordedAt = before.RecordedAt.AddMilliseconds(1);

        await _service.ImportAsync(Request(before, after), CancellationToken.None);

        Assert.Equal("GOLD", Assert.Single(_snapshots.Snapshots).Tier);
    }

    private static RankImportRequestDto Request(params ImportedRankDto[] points) => new RankImportRequestDto { Points = points.ToList() };

    private static ImportedRankDto Point(int daysAgo, string tier) =>
        new ImportedRankDto { Tier = tier, Division = "II", LeaguePoints = 10, RecordedAt = Now.AddDays(-daysAgo) };
}
