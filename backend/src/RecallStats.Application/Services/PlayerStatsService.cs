using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage des statistiques du compte suivi : rang, LP, victoires et défaites par file.</summary>
public class PlayerStatsService : IPlayerStatsService
{
    private const int LastDaysCount = 30;
    private const int MatchSaveBatchSize = 20;

    private static readonly IReadOnlyList<RankedQueue> _queues = new List<RankedQueue> { RankedQueue.SoloDuo, RankedQueue.Flex };

    private readonly ITrackedAccountRepository _trackedAccounts;
    private readonly IRankedQueueStatsRepository _queueStats;
    private readonly IRankedMatchRepository _matches;
    private readonly IRiotStatsClient _riot;
    private readonly TimeProvider _timeProvider;
    private readonly PlayerStatsRefreshLock _refreshLock;

    /// <summary>Initialise le service avec ses stockages, l'accès à Riot, l'horloge et le verrou de mise à jour.</summary>
    /// <param name="trackedAccounts">Le stockage du compte suivi.</param>
    /// <param name="queueStats">Le dernier état connu des files classées.</param>
    /// <param name="matches">Les parties classées déjà lues.</param>
    /// <param name="riot">La lecture des données de Riot.</param>
    /// <param name="timeProvider">L'horloge, pour les périodes et la date de mise à jour.</param>
    /// <param name="refreshLock">Le verrou partagé entre les requêtes.</param>
    public PlayerStatsService(
        ITrackedAccountRepository trackedAccounts,
        IRankedQueueStatsRepository queueStats,
        IRankedMatchRepository matches,
        IRiotStatsClient riot,
        TimeProvider timeProvider,
        PlayerStatsRefreshLock refreshLock)
    {
        _trackedAccounts = trackedAccounts;
        _queueStats = queueStats;
        _matches = matches;
        _riot = riot;
        _timeProvider = timeProvider;
        _refreshLock = refreshLock;
    }

    /// <inheritdoc />
    public async Task<Result<PlayerStatsDto>> GetAsync(PlayerStatsQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _trackedAccounts.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        Error periodError = ValidatePeriod(query);
        if (periodError != Error.None)
        {
            return periodError;
        }

        (DateTimeOffset From, DateTimeOffset To)? interval = GetInterval(query);
        bool refreshFailed = false;

        await _refreshLock.Semaphore.WaitAsync(ct);
        try
        {
            await RefreshAsync(account, interval, ct);
        }
        catch (ExternalServiceUnavailableException)
        {
            // Sans aucune statistique déjà connue, il n'y a rien à montrer : la panne remonte telle quelle.
            IReadOnlyList<RankedQueueStats> known = await _queueStats.GetAsync(account.Puuid, ct);
            if (known.Count == 0)
            {
                throw;
            }

            refreshFailed = true;
        }
        finally
        {
            _refreshLock.Semaphore.Release();
        }

        IReadOnlyList<RankedQueueStats> stored = await _queueStats.GetAsync(account.Puuid, ct);
        PlayerStatsDto stats = new PlayerStatsDto
        {
            Period = query.Period,
            From = query.Period == StatsPeriod.Custom ? query.From : null,
            To = query.Period == StatsPeriod.Custom ? query.To : null,
            UpdatedAt = stored.Count > 0 ? stored.Min(s => s.UpdatedAt) : _timeProvider.GetUtcNow(),
            RefreshFailed = refreshFailed
        };

        foreach (RankedQueue queue in _queues)
        {
            RankedQueueStats? queueStats = stored.FirstOrDefault(s => s.Queue == queue);
            stats.Queues.Add(await BuildQueueAsync(account.Puuid, queue, queueStats, interval, ct));
        }

        return stats;
    }

    private static Error ValidatePeriod(PlayerStatsQueryDto query)
    {
        if (query.Period != StatsPeriod.Custom)
        {
            return Error.None;
        }

        if (query.From is null || query.To is null)
        {
            return PlayerStatsErrors.MissingDates;
        }

        return query.To < query.From ? PlayerStatsErrors.InvalidPeriod : Error.None;
    }

    private (DateTimeOffset From, DateTimeOffset To)? GetInterval(PlayerStatsQueryDto query)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();
        return query.Period switch
        {
            StatsPeriod.Last30Days => (now.AddDays(-LastDaysCount), now),
            StatsPeriod.Custom when query.From is DateOnly from && query.To is DateOnly to => (StartOfDay(from), StartOfDay(to.AddDays(1))),
            _ => null
        };
    }

    // Les dates choisies s'entendent dans le fuseau du joueur, celui de la machine.
    private DateTimeOffset StartOfDay(DateOnly day)
    {
        DateTime local = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, _timeProvider.LocalTimeZone), TimeSpan.Zero);
    }

    private async Task RefreshAsync(TrackedAccount account, (DateTimeOffset From, DateTimeOffset To)? interval, CancellationToken ct)
    {
        IReadOnlyList<RiotLeagueEntryDto> entries = await _riot.GetLeagueEntriesAsync(account.Puuid, account.Region, ct);
        DateTimeOffset now = _timeProvider.GetUtcNow();

        List<RankedQueueStats> stats = new List<RankedQueueStats>();
        foreach (RankedQueue queue in _queues)
        {
            RiotLeagueEntryDto? entry = entries.FirstOrDefault(e => e.Queue == queue);
            stats.Add(new RankedQueueStats
            {
                Puuid = account.Puuid,
                Queue = queue,
                IsRanked = entry is not null,
                Tier = entry?.Tier ?? string.Empty,
                Division = entry?.Division ?? string.Empty,
                LeaguePoints = entry?.LeaguePoints ?? 0,
                Wins = entry?.Wins ?? 0,
                Losses = entry?.Losses ?? 0,
                UpdatedAt = now
            });
        }

        await _queueStats.ReplaceAsync(account.Puuid, stats, ct);

        if (interval is not null)
        {
            foreach (RankedQueue queue in _queues)
            {
                await SyncMatchesAsync(account, queue, interval.Value.From, interval.Value.To, ct);
            }
        }
    }

    // Seules les parties encore inconnues sont lues chez Riot : un appel par partie, avec une limite d'appels par minute.
    private async Task SyncMatchesAsync(TrackedAccount account, RankedQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        IReadOnlyList<string> ids = await _riot.GetMatchIdsAsync(account.Puuid, account.Region, queue, from, to, ct);
        IReadOnlySet<string> known = await _matches.GetKnownIdsAsync(account.Puuid, ids, ct);

        List<RankedMatch> batch = new List<RankedMatch>();
        try
        {
            foreach (string id in ids.Where(id => !known.Contains(id)))
            {
                RiotMatchDto? match = await _riot.GetMatchAsync(id, account.Puuid, account.Region, ct);
                if (match is null)
                {
                    continue;
                }

                batch.Add(ToEntity(account.Puuid, match));
                if (batch.Count >= MatchSaveBatchSize)
                {
                    await _matches.AddRangeAsync(batch, ct);
                    batch.Clear();
                }
            }
        }
        finally
        {
            // Les parties déjà lues sont gardées même si Riot cesse de répondre en cours de route.
            if (batch.Count > 0)
            {
                await _matches.AddRangeAsync(batch, CancellationToken.None);
            }
        }
    }

    private async Task<QueueStatsDto> BuildQueueAsync(
        string puuid,
        RankedQueue queue,
        RankedQueueStats? stats,
        (DateTimeOffset From, DateTimeOffset To)? interval,
        CancellationToken ct)
    {
        bool isRanked = stats?.IsRanked ?? false;
        int wins = stats?.Wins ?? 0;
        int losses = stats?.Losses ?? 0;

        if (interval is not null)
        {
            IReadOnlyList<RankedMatch> matches = await _matches.GetAsync(puuid, queue, interval.Value.From, interval.Value.To, ct);
            wins = matches.Count(m => !m.IsRemake && m.Win);
            losses = matches.Count(m => !m.IsRemake && !m.Win);
        }

        return new QueueStatsDto
        {
            Queue = queue,
            QueueLabel = RankLabels.Queue(queue),
            IsRanked = isRanked,
            Tier = isRanked && stats is not null ? stats.Tier : string.Empty,
            RankLabel = isRanked && stats is not null ? RankLabels.Rank(stats.Tier, stats.Division) : RankLabels.Unranked,
            LeaguePoints = isRanked && stats is not null ? stats.LeaguePoints : 0,
            Wins = wins,
            Losses = losses,
            WinRate = WinRate(wins, losses)
        };
    }

    private static double WinRate(int wins, int losses)
    {
        int games = wins + losses;
        return games == 0 ? 0 : Math.Round(wins * 100.0 / games, 1, MidpointRounding.AwayFromZero);
    }

    private static RankedMatch ToEntity(string puuid, RiotMatchDto match)
    {
        return new RankedMatch
        {
            MatchId = match.MatchId,
            Puuid = puuid,
            Queue = match.Queue,
            GameEndAt = match.GameEndAt,
            Win = match.Win,
            IsRemake = match.IsRemake,
            Role = match.Role,
            ChampionName = match.ChampionName
        };
    }
}
