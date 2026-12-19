using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage de l'historique du rang dans la base SQLite locale.</summary>
public class EfRankSnapshotRepository : IRankSnapshotRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfRankSnapshotRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task AddAsync(RankSnapshot snapshot, CancellationToken ct)
    {
        _context.RankSnapshots.Add(snapshot);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task ReplaceImportedAsync(string puuid, RankedQueue queue, IReadOnlyList<RankSnapshot> snapshots, CancellationToken ct)
    {
        List<RankSnapshot> previous = await _context.RankSnapshots
            .Where(s => s.Puuid == puuid && s.Queue == queue && s.IsImported)
            .ToListAsync(ct);

        // Un seul enregistrement : l'ancien import ne disparaît que si le nouveau est écrit.
        _context.RankSnapshots.RemoveRange(previous);
        _context.RankSnapshots.AddRange(snapshots);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RankSnapshot>> GetAsync(string puuid, RankedQueue queue, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
    {
        IQueryable<RankSnapshot> query = _context.RankSnapshots.AsNoTracking().Where(s => s.Puuid == puuid && s.Queue == queue);
        if (from is not null)
        {
            query = query.Where(s => s.RecordedAt >= from.Value);
        }

        if (to is not null)
        {
            query = query.Where(s => s.RecordedAt < to.Value);
        }

        return await query.OrderBy(s => s.RecordedAt).ThenBy(s => s.Id).ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<DateTimeOffset?> GetFirstRecordedAtAsync(string puuid, RankedQueue queue, CancellationToken ct)
    {
        RankSnapshot? first = await _context.RankSnapshots.AsNoTracking()
            .Where(s => s.Puuid == puuid && s.Queue == queue)
            .OrderBy(s => s.RecordedAt)
            .FirstOrDefaultAsync(ct);
        return first?.RecordedAt;
    }
}
