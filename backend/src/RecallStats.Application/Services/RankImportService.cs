using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage de l'import d'un historique de rang (ADR 0020).</summary>
public class RankImportService : IRankImportService
{
    private static readonly IReadOnlySet<string> _tiers = new HashSet<string>
    {
        "IRON", "BRONZE", "SILVER", "GOLD", "PLATINUM", "EMERALD", "DIAMOND", "MASTER", "GRANDMASTER", "CHALLENGER"
    };

    private static readonly IReadOnlySet<string> _divisions = new HashSet<string> { "IV", "III", "II", "I" };

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IRankSnapshotRepository _snapshots;
    private readonly PlayerStatsRefreshLock _refreshLock;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages, le verrou des mises à jour et l'horloge.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="snapshots">L'historique des relevés de rang.</param>
    /// <param name="refreshLock">Le verrou partagé avec la mise à jour des statistiques.</param>
    /// <param name="timeProvider">L'horloge.</param>
    public RankImportService(IRequestedPlayer requestedPlayer, IRankSnapshotRepository snapshots, PlayerStatsRefreshLock refreshLock, TimeProvider timeProvider)
    {
        _requestedPlayer = requestedPlayer;
        _snapshots = snapshots;
        _refreshLock = refreshLock;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<RankImportResultDto>> ImportAsync(RankImportRequestDto request, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        if (request.Points.Any(p => !_tiers.Contains(p.Tier) || !_divisions.Contains(p.Division)))
        {
            return RankImportErrors.UnknownRank;
        }

        // Aucun relevé ne doit être pris entre la lecture du début de l'historique et l'ajout.
        await _refreshLock.Semaphore.WaitAsync(ct);
        try
        {
            int added = 0;
            DateTimeOffset now = _timeProvider.GetUtcNow();
            foreach (IGrouping<RankedQueue, ImportedRankDto> queue in request.Points.GroupBy(p => p.Queue))
            {
                IReadOnlyList<RankSnapshot> known = await _snapshots.GetAsync(account.Puuid, queue.Key, null, null, ct);
                DateTimeOffset end = known.FirstOrDefault(s => !s.IsImported)?.RecordedAt ?? now;
                List<RankSnapshot> imported = RankImportCleaning.Clean(queue.ToList())
                    .Where(p => p.RecordedAt < end)
                    .Select(p => ToSnapshot(account.Puuid, p))
                    .ToList();

                // Une lecture sans rien d'antérieur à l'application ne doit pas effacer un import précédent.
                if (imported.Count > 0)
                {
                    await _snapshots.ReplaceImportedAsync(account.Puuid, queue.Key, imported, ct);
                    added += imported.Count;
                }
            }

            return new RankImportResultDto { Added = added, Ignored = request.Points.Count - added };
        }
        finally
        {
            _refreshLock.Semaphore.Release();
        }
    }

    private static RankSnapshot ToSnapshot(string puuid, ImportedRankDto point)
    {
        return new RankSnapshot
        {
            Puuid = puuid,
            Queue = point.Queue,
            Tier = point.Tier,
            Division = point.Division,
            LeaguePoints = point.LeaguePoints,
            RecordedAt = point.RecordedAt.ToUniversalTime(),
            IsImported = true
        };
    }
}
