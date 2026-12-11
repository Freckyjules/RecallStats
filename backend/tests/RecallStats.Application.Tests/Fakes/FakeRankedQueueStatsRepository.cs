using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Dernier état connu des files classées, en mémoire.</summary>
public class FakeRankedQueueStatsRepository : IRankedQueueStatsRepository
{
    private readonly List<RankedQueueStats> _stats;

    /// <summary>Toutes les files stockées, tous joueurs confondus.</summary>
    public List<RankedQueueStats> Stats
    {
        get { return _stats; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeRankedQueueStatsRepository()
    {
        _stats = new List<RankedQueueStats>();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RankedQueueStats>> GetAsync(string puuid, CancellationToken ct)
    {
        IReadOnlyList<RankedQueueStats> result = _stats.Where(s => s.Puuid == puuid).ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task ReplaceAsync(string puuid, IReadOnlyList<RankedQueueStats> stats, CancellationToken ct)
    {
        _stats.RemoveAll(s => s.Puuid == puuid);
        _stats.AddRange(stats);
        return Task.CompletedTask;
    }
}
