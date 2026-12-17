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

/// <summary>Tests de la courbe d'évolution du rang de <see cref="RankHistoryService"/>.</summary>
public class RankHistoryServiceTests
{
    private const string Puuid = "puuid-zephyr";

    private readonly FakeRequestedPlayer _accounts;
    private readonly FakeRankSnapshotRepository _snapshots;
    private readonly FakeTimeProvider _time;
    private readonly RankHistoryService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, aucun relevé ; on est le 11/12/2026 au soir.</summary>
    public RankHistoryServiceTests()
    {
        _accounts = new FakeRequestedPlayer();
        _accounts.Account = new TrackedAccount { Puuid = Puuid, GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _snapshots = new FakeRankSnapshotRepository();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new RankHistoryService(_accounts, _snapshots, _time);
    }

    /// <summary>Sans compte suivi, il n'y a pas de courbe.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenNoAccountIsTracked()
    {
        _accounts.Account = null;

        Result<RankHistoryDto> result = await _service.GetAsync(new RankHistoryQueryDto(), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    /// <summary>Par partie, chaque relevé est un point, avec le gain ou la perte de LP, le résultat et le champion.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnOnePointPerSnapshot_WhenViewIsPerGame()
    {
        Add(1, 10, "II", 45, win: true);
        Add(1, 11, "II", 63, win: true);
        Add(1, 12, "II", 47, win: false);

        RankHistoryDto history = await GetValueAsync(new RankHistoryQueryDto());

        Assert.Equal(new int?[] { null, 18, -16 }, history.Points.Select(p => p.LeaguePointsChange));
        Assert.Equal(false, history.Points[2].Win);
        Assert.Equal("Ahri", history.Points[2].ChampionName);
    }

    /// <summary>Par jour, on garde le rang de fin de journée.</summary>
    [Fact]
    public async Task GetAsync_ShouldKeepLastSnapshotOfEachDay_WhenViewIsPerDay()
    {
        Add(1, 10, "II", 45, win: true);
        Add(2, 10, "II", 63, win: true);
        Add(2, 18, "II", 47, win: false);

        RankHistoryDto history = await GetValueAsync(new RankHistoryQueryDto { View = RankHistoryView.PerDay });

        Assert.Equal(new[] { new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 2) }, history.Points.Select(p => p.Date));
        Assert.Equal(47, history.Points[1].LeaguePoints);
        Assert.Equal(2, history.Points[1].LeaguePointsChange);
        Assert.Null(history.Points[1].Win);
    }

    /// <summary>Par jour, un jour sans partie reprend le rang de la veille : la montée n'apparaît que le jour joué.</summary>
    [Fact]
    public async Task GetAsync_ShouldRepeatPreviousRank_WhenDayHasNoGameInPerDayView()
    {
        Add(1, 10, "II", 45, win: true);
        Add(4, 10, "II", 63, win: true);

        RankHistoryDto history = await GetValueAsync(new RankHistoryQueryDto { View = RankHistoryView.PerDay });

        Assert.Equal(new[] { 1, 2, 3, 4 }, history.Points.Select(p => p.Date.Day));
        Assert.Equal(new[] { true, false, false, true }, history.Points.Select(p => p.Played));
        Assert.Equal(new[] { 45, 45, 45, 63 }, history.Points.Select(p => p.LeaguePoints));
        Assert.Equal(18, history.Points[3].LeaguePointsChange);
    }

    /// <summary>Par partie, aucun point n'est ajouté entre deux jours joués.</summary>
    [Fact]
    public async Task GetAsync_ShouldNotAddDaysWithoutGame_WhenViewIsPerGame()
    {
        Add(1, 10, "II", 45, win: true);
        Add(4, 10, "II", 63, win: true);

        RankHistoryDto history = await GetValueAsync(new RankHistoryQueryDto());

        Assert.Equal(2, history.Points.Count);
    }

    /// <summary>La période filtre les points, mais le début de l'historique reste le tout premier relevé.</summary>
    [Fact]
    public async Task GetAsync_ShouldFilterPointsByPeriod_AndKeepHistoryStart()
    {
        AddAt(_time.GetUtcNow().AddDays(-40), 45);
        AddAt(_time.GetUtcNow().AddDays(-2), 63);

        RankHistoryDto history = await GetValueAsync(new RankHistoryQueryDto { Period = StatsPeriod.Last30Days });

        Assert.Single(history.Points);
        Assert.Equal(new DateOnly(2026, 11, 1), history.HistoryStart);
    }

    /// <summary>Les repères de l'axe couvrent les divisions traversées.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnAxisMarks_ForDivisionsCrossed()
    {
        Add(1, 10, "III", 90, win: true);
        Add(1, 11, "II", 10, win: true);

        RankHistoryDto history = await GetValueAsync(new RankHistoryQueryDto());

        Assert.Equal(new[] { "Or III", "Or II" }, history.Axis.Select(m => m.Label));
        Assert.True(history.Points[1].Score > history.Points[0].Score);
    }

    private void Add(int day, int hour, string division, int leaguePoints, bool win)
    {
        _snapshots.Snapshots.Add(new RankSnapshot
        {
            Puuid = Puuid,
            Queue = RankedQueue.SoloDuo,
            Tier = "GOLD",
            Division = division,
            LeaguePoints = leaguePoints,
            RecordedAt = new DateTimeOffset(2026, 12, day, hour, 0, 0, TimeSpan.Zero),
            Win = win,
            ChampionName = "Ahri"
        });
    }

    private void AddAt(DateTimeOffset recordedAt, int leaguePoints)
    {
        _snapshots.Snapshots.Add(new RankSnapshot { Puuid = Puuid, Queue = RankedQueue.SoloDuo, Tier = "GOLD", Division = "II", LeaguePoints = leaguePoints, RecordedAt = recordedAt });
    }

    private async Task<RankHistoryDto> GetValueAsync(RankHistoryQueryDto query)
    {
        Result<RankHistoryDto> result = await _service.GetAsync(query, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
