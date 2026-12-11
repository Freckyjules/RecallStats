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

/// <summary>Tests des cas d'usage de <see cref="PlayerStatsService"/>.</summary>
public class PlayerStatsServiceTests
{
    private const string Puuid = "puuid-zephyr";

    private readonly FakeTrackedAccountRepository _accounts;
    private readonly FakeRankedQueueStatsRepository _queueStats;
    private readonly FakeRankedMatchRepository _matches;
    private readonly FakeRankSnapshotRepository _snapshots;
    private readonly FakeRiotStatsClient _riot;
    private readonly FakeTimeProvider _time;
    private readonly PlayerStatsService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, Riot ne connaît encore ni classement ni partie.</summary>
    public PlayerStatsServiceTests()
    {
        _accounts = new FakeTrackedAccountRepository();
        _accounts.Account = new TrackedAccount { Puuid = Puuid, GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _queueStats = new FakeRankedQueueStatsRepository();
        _matches = new FakeRankedMatchRepository();
        _snapshots = new FakeRankSnapshotRepository();
        _riot = new FakeRiotStatsClient();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new PlayerStatsService(_accounts, _queueStats, _matches, _snapshots, _riot, _time, new PlayerStatsRefreshLock());
    }

    /// <summary>Sans compte suivi, il n'y a pas de statistiques.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenNoAccountIsTracked()
    {
        _accounts.Account = null;

        Result<PlayerStatsDto> result = await _service.GetAsync(new PlayerStatsQueryDto(), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    /// <summary>Les deux files sont toujours renvoyées, Solo/Duo en premier, même sans classement.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnSoloDuoThenFlex_WhenPlayerIsUnranked()
    {
        PlayerStatsDto stats = await GetValueAsync(new PlayerStatsQueryDto());

        Assert.Equal(new[] { RankedQueue.SoloDuo, RankedQueue.Flex }, stats.Queues.Select(q => q.Queue));
        Assert.All(stats.Queues, q => Assert.Equal(RankLabels.Unranked, q.RankLabel));
    }

    /// <summary>Sur la saison, le rang, les LP et le bilan viennent du classement Riot.</summary>
    [Fact]
    public async Task GetAsync_ShouldUseLeagueRecord_WhenPeriodIsSeason()
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "GOLD", "II", 45, 40, 35));

        QueueStatsDto soloDuo = (await GetValueAsync(new PlayerStatsQueryDto())).Queues[0];

        Assert.Equal("Or II", soloDuo.RankLabel);
        Assert.Equal(45, soloDuo.LeaguePoints);
        Assert.Equal(40, soloDuo.Wins);
        Assert.Equal(35, soloDuo.Losses);
        Assert.Equal(53.3, soloDuo.WinRate);
    }

    /// <summary>Le pourcentage de victoires est arrondi à un chiffre après la virgule.</summary>
    /// <param name="wins">Victoires.</param>
    /// <param name="losses">Défaites.</param>
    /// <param name="expected">Pourcentage attendu.</param>
    [Theory]
    [InlineData(12, 8, 60.0)]
    [InlineData(2, 1, 66.7)]
    [InlineData(1, 2, 33.3)]
    [InlineData(10, 0, 100.0)]
    public async Task GetAsync_ShouldRoundWinRateToOneDecimal(int wins, int losses, double expected)
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "GOLD", "II", 0, wins, losses));

        QueueStatsDto soloDuo = (await GetValueAsync(new PlayerStatsQueryDto())).Queues[0];

        Assert.Equal(expected, soloDuo.WinRate);
    }

    /// <summary>Sur les 30 derniers jours, seules les parties de la période comptent, et les remakes sont ignorés.</summary>
    [Fact]
    public async Task GetAsync_ShouldCountMatchesOfPeriod_WhenPeriodIsLast30Days()
    {
        _riot.Matches.Add(Match("EUW1_1", RankedQueue.SoloDuo, daysAgo: 2, win: true));
        _riot.Matches.Add(Match("EUW1_2", RankedQueue.SoloDuo, daysAgo: 10, win: false));
        _riot.Matches.Add(Match("EUW1_3", RankedQueue.SoloDuo, daysAgo: 5, win: false, isRemake: true));
        _riot.Matches.Add(Match("EUW1_4", RankedQueue.SoloDuo, daysAgo: 40, win: true));
        _riot.Matches.Add(Match("EUW1_5", RankedQueue.Flex, daysAgo: 3, win: true));

        PlayerStatsDto stats = await GetValueAsync(new PlayerStatsQueryDto { Period = StatsPeriod.Last30Days });

        Assert.Equal(1, stats.Queues[0].Wins);
        Assert.Equal(1, stats.Queues[0].Losses);
        Assert.Equal(1, stats.Queues[1].Wins);
    }

    /// <summary>Une partie déjà gardée en local n'est pas relue chez Riot.</summary>
    [Fact]
    public async Task GetAsync_ShouldReadOnlyUnknownMatches_WhenSomeAreAlreadyStored()
    {
        _riot.Matches.Add(Match("EUW1_1", RankedQueue.SoloDuo, daysAgo: 2, win: true));
        _riot.Matches.Add(Match("EUW1_2", RankedQueue.SoloDuo, daysAgo: 3, win: true));
        await GetValueAsync(new PlayerStatsQueryDto { Period = StatsPeriod.Last30Days });
        _riot.Matches.Add(Match("EUW1_3", RankedQueue.SoloDuo, daysAgo: 1, win: false));

        PlayerStatsDto stats = await GetValueAsync(new PlayerStatsQueryDto { Period = StatsPeriod.Last30Days });

        Assert.Equal(3, _riot.MatchReadCount);
        Assert.Equal(3, stats.Queues[0].Wins + stats.Queues[0].Losses);
    }

    /// <summary>Entre deux dates, les deux jours choisis sont inclus.</summary>
    [Fact]
    public async Task GetAsync_ShouldIncludeBothDays_WhenPeriodIsCustom()
    {
        _riot.Matches.Add(MatchAt("EUW1_1", new DateTimeOffset(2026, 11, 1, 0, 30, 0, TimeSpan.Zero), win: true));
        _riot.Matches.Add(MatchAt("EUW1_2", new DateTimeOffset(2026, 11, 15, 23, 30, 0, TimeSpan.Zero), win: false));
        _riot.Matches.Add(MatchAt("EUW1_3", new DateTimeOffset(2026, 11, 16, 0, 30, 0, TimeSpan.Zero), win: true));
        PlayerStatsQueryDto query = new PlayerStatsQueryDto { Period = StatsPeriod.Custom, From = new DateOnly(2026, 11, 1), To = new DateOnly(2026, 11, 15) };

        QueueStatsDto soloDuo = (await GetValueAsync(query)).Queues[0];

        Assert.Equal(1, soloDuo.Wins);
        Assert.Equal(1, soloDuo.Losses);
    }

    /// <summary>Une date de fin avant la date de début est refusée.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenEndDateIsBeforeStartDate()
    {
        PlayerStatsQueryDto query = new PlayerStatsQueryDto { Period = StatsPeriod.Custom, From = new DateOnly(2026, 11, 15), To = new DateOnly(2026, 11, 1) };

        Result<PlayerStatsDto> result = await _service.GetAsync(query, CancellationToken.None);

        Assert.Equal(PlayerStatsErrors.InvalidPeriod, result.Error);
    }

    /// <summary>Une période entre deux dates sans date de fin est refusée.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenCustomPeriodHasNoEndDate()
    {
        PlayerStatsQueryDto query = new PlayerStatsQueryDto { Period = StatsPeriod.Custom, From = new DateOnly(2026, 11, 1) };

        Result<PlayerStatsDto> result = await _service.GetAsync(query, CancellationToken.None);

        Assert.Equal(PlayerStatsErrors.MissingDates, result.Error);
    }

    /// <summary>Quand Riot tombe, les dernières statistiques connues sont renvoyées avec leur date.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnLastKnownStats_WhenRiotIsUnavailable()
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "GOLD", "II", 45, 40, 35));
        DateTimeOffset loadedAt = _time.GetUtcNow();
        await GetValueAsync(new PlayerStatsQueryDto());
        _time.Advance(TimeSpan.FromHours(2));
        _riot.IsUnavailable = true;

        PlayerStatsDto stats = await GetValueAsync(new PlayerStatsQueryDto());

        Assert.True(stats.RefreshFailed);
        Assert.Equal(loadedAt, stats.UpdatedAt);
        Assert.Equal("Or II", stats.Queues[0].RankLabel);
    }

    /// <summary>Quand Riot tombe avant tout premier chargement, la panne remonte.</summary>
    [Fact]
    public async Task GetAsync_ShouldThrow_WhenRiotIsUnavailableAndNothingIsKnown()
    {
        _riot.IsUnavailable = true;

        await Assert.ThrowsAsync<ExternalServiceUnavailableException>(
            () => _service.GetAsync(new PlayerStatsQueryDto(), CancellationToken.None));
    }

    /// <summary>Le premier passage relève le rang de chaque file classée, et seulement d'elles.</summary>
    [Fact]
    public async Task GetAsync_ShouldRecordFirstSnapshot_ForEachRankedQueue()
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "GOLD", "II", 45, 40, 35));

        await GetValueAsync(new PlayerStatsQueryDto());

        RankSnapshot snapshot = Assert.Single(_snapshots.Snapshots);
        Assert.Equal(RankedQueue.SoloDuo, snapshot.Queue);
        Assert.Equal(45, snapshot.LeaguePoints);
    }

    /// <summary>Une partie jouée depuis le dernier passage donne un relevé avec son résultat et son champion.</summary>
    [Fact]
    public async Task GetAsync_ShouldRecordSnapshotWithLastMatch_WhenAGameWasPlayed()
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "GOLD", "II", 45, 40, 35));
        await GetValueAsync(new PlayerStatsQueryDto());
        _time.Advance(TimeSpan.FromMinutes(40));
        _riot.Entries[0] = Entry(RankedQueue.SoloDuo, "GOLD", "II", 63, 41, 35);
        _riot.Matches.Add(new RiotMatchDto { MatchId = "EUW1_9", Queue = RankedQueue.SoloDuo, GameEndAt = _time.GetUtcNow().AddMinutes(-3), Win = true, ChampionName = "Ahri" });

        await GetValueAsync(new PlayerStatsQueryDto());

        RankSnapshot snapshot = _snapshots.Snapshots[^1];
        Assert.Equal(2, _snapshots.Snapshots.Count);
        Assert.Equal(63, snapshot.LeaguePoints);
        Assert.True(snapshot.Win);
        Assert.Equal("Ahri", snapshot.ChampionName);
    }

    /// <summary>Sans partie ni changement de rang, aucun nouveau relevé n'est pris.</summary>
    [Fact]
    public async Task GetAsync_ShouldNotRecordSnapshot_WhenNothingChanged()
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "GOLD", "II", 45, 40, 35));
        await GetValueAsync(new PlayerStatsQueryDto());

        await GetValueAsync(new PlayerStatsQueryDto());

        Assert.Single(_snapshots.Snapshots);
    }

    /// <summary>Des LP perdus sans partie (inactivité) sont relevés, sans partie associée.</summary>
    [Fact]
    public async Task GetAsync_ShouldRecordSnapshotWithoutMatch_WhenRankChangedWithoutGame()
    {
        _riot.Entries.Add(Entry(RankedQueue.SoloDuo, "DIAMOND", "I", 50, 40, 35));
        await GetValueAsync(new PlayerStatsQueryDto());
        _riot.Entries[0] = Entry(RankedQueue.SoloDuo, "DIAMOND", "I", 25, 40, 35);

        await GetValueAsync(new PlayerStatsQueryDto());

        Assert.Equal(2, _snapshots.Snapshots.Count);
        Assert.Null(_snapshots.Snapshots[^1].Win);
    }

    private async Task<PlayerStatsDto> GetValueAsync(PlayerStatsQueryDto query)
    {
        Result<PlayerStatsDto> result = await _service.GetAsync(query, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private static RiotLeagueEntryDto Entry(RankedQueue queue, string tier, string division, int leaguePoints, int wins, int losses)
    {
        return new RiotLeagueEntryDto { Queue = queue, Tier = tier, Division = division, LeaguePoints = leaguePoints, Wins = wins, Losses = losses };
    }

    private RiotMatchDto Match(string matchId, RankedQueue queue, int daysAgo, bool win, bool isRemake = false)
    {
        return new RiotMatchDto { MatchId = matchId, Queue = queue, GameEndAt = _time.GetUtcNow().AddDays(-daysAgo), Win = win, IsRemake = isRemake };
    }

    private static RiotMatchDto MatchAt(string matchId, DateTimeOffset gameEndAt, bool win)
    {
        return new RiotMatchDto { MatchId = matchId, Queue = RankedQueue.SoloDuo, GameEndAt = gameEndAt, Win = win };
    }
}
