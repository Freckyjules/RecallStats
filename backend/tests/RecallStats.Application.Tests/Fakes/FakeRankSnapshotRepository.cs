using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Historique des relevés de rang, en mémoire.</summary>
public class FakeRankSnapshotRepository : IRankSnapshotRepository
{
    private readonly List<RankSnapshot> _snapshots;

    /// <summary>Tous les relevés enregistrés, dans l'ordre d'ajout.</summary>
    public List<RankSnapshot> Snapshots
    {
        get { return _snapshots; }
    }

    /// <summary>Initialise un historique vide.</summary>
    public FakeRankSnapshotRepository()
    {
        _snapshots = new List<RankSnapshot>();
    }

    /// <inheritdoc />
    public Task AddAsync(RankSnapshot snapshot, CancellationToken ct)
    {
        _snapshots.Add(snapshot);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task ReplaceImportedAsync(string puuid, RankedQueue queue, IReadOnlyList<RankSnapshot> snapshots, CancellationToken ct)
    {
        _snapshots.RemoveAll(s => s.Puuid == puuid && s.Queue == queue && s.IsImported);
        _snapshots.AddRange(snapshots);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RankSnapshot>> GetAsync(string puuid, RankedQueue queue, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
    {
        IReadOnlyList<RankSnapshot> result = _snapshots
            .Where(s => s.Puuid == puuid && s.Queue == queue && (from is null || s.RecordedAt >= from) && (to is null || s.RecordedAt < to))
            .OrderBy(s => s.RecordedAt)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<DateTimeOffset?> GetFirstRecordedAtAsync(string puuid, RankedQueue queue, CancellationToken ct)
    {
        DateTimeOffset? first = _snapshots.Where(s => s.Puuid == puuid && s.Queue == queue).Select(s => (DateTimeOffset?)s.RecordedAt).Min();
        return Task.FromResult(first);
    }
}
