using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests du relevé automatique du rang par <see cref="RankSurveyService"/>.</summary>
public class RankSurveyServiceTests
{
    private readonly FakeTrackedAccountRepository _accounts;
    private readonly FakeRankSnapshotRepository _snapshots;
    private readonly FakeRiotStatsClient _riot;
    private readonly FakeRiotAccountClient _riotAccounts;
    private readonly RankSurveyService _service;

    /// <summary>Prépare un service neuf : Zephyr puis Nova sont suivis, et classés en Solo/Duo.</summary>
    public RankSurveyServiceTests()
    {
        _accounts = new FakeTrackedAccountRepository();
        _snapshots = new FakeRankSnapshotRepository();
        _riot = new FakeRiotStatsClient();
        _riotAccounts = new FakeRiotAccountClient();
        _riot.Entries.Add(new RiotLeagueEntryDto { Queue = RankedQueue.SoloDuo, Tier = "GOLD", Division = "II", LeaguePoints = 45, Wins = 40, Losses = 35 });
        FakeTimeProvider time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 20, 0, 0, TimeSpan.Zero));
        PlayerStatsService playerStats = new PlayerStatsService(
            _accounts, new FakeRankedQueueStatsRepository(), new FakePlayedMatchRepository(), _snapshots, _riot, time, new PlayerStatsRefreshLock());
        _service = new RankSurveyService(_accounts, playerStats, _riotAccounts, NullLogger<RankSurveyService>.Instance);
        _accounts.SetCurrentAsync(Account("zephyr"), CancellationToken.None);
        _accounts.SetCurrentAsync(Account("nova"), CancellationToken.None);
    }

    /// <summary>Tous les joueurs suivis sont relevés, affichés ou non.</summary>
    [Fact]
    public async Task SurveyAllAsync_ShouldRecordEveryTrackedPlayer()
    {
        int surveyed = await _service.SurveyAllAsync(CancellationToken.None);

        Assert.Equal(2, surveyed);
        Assert.Equal(new[] { "zephyr", "nova" }, _snapshots.Snapshots.Select(s => s.Puuid));
    }

    /// <summary>Sans changement de rang, une nouvelle vérification n'ajoute aucun point.</summary>
    [Fact]
    public async Task SurveyAllAsync_ShouldNotRecordAgain_WhenNothingChanged()
    {
        await _service.SurveyAllAsync(CancellationToken.None);

        await _service.SurveyAllAsync(CancellationToken.None);

        Assert.Equal(2, _snapshots.Snapshots.Count);
    }

    /// <summary>Un joueur que Riot refuse n'empêche pas de relever les suivants.</summary>
    [Fact]
    public async Task SurveyAllAsync_ShouldContinue_WhenOnePlayerFails()
    {
        _riot.UnavailablePuuid = "zephyr";

        int surveyed = await _service.SurveyAllAsync(CancellationToken.None);

        Assert.Equal(1, surveyed);
        Assert.Equal("nova", Assert.Single(_snapshots.Snapshots).Puuid);
    }

    /// <summary>Un identifiant refusé après un changement de clé Riot est remplacé, et le joueur relevé dans la foulée.</summary>
    [Fact]
    public async Task SurveyAllAsync_ShouldFindPlayerAgain_WhenRiotRefusesItsPuuid()
    {
        _riot.UnavailablePuuid = "zephyr";
        _riotAccounts.AddPlayer("zephyr", "EUW", "EUW");

        int surveyed = await _service.SurveyAllAsync(CancellationToken.None);

        IReadOnlyList<TrackedAccount> accounts = await _accounts.GetAllAsync(CancellationToken.None);
        Assert.Equal(2, surveyed);
        Assert.DoesNotContain(accounts, a => a.Puuid == "zephyr");
        Assert.Equal(2, accounts.Count);
    }

    private static TrackedAccount Account(string puuid)
    {
        return new TrackedAccount { Puuid = puuid, GameName = puuid, TagLine = "EUW", Region = "EUW" };
    }
}
