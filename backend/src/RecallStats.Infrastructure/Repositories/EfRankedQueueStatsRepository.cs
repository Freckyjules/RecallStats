using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage du dernier état connu des files classées dans la base SQLite locale.</summary>
public class EfRankedQueueStatsRepository : IRankedQueueStatsRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfRankedQueueStatsRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RankedQueueStats>> GetAsync(string puuid, CancellationToken ct)
    {
        return await _context.RankedQueueStats.AsNoTracking().Where(s => s.Puuid == puuid).ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task ReplaceAsync(string puuid, IReadOnlyList<RankedQueueStats> stats, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync(ct);
        await _context.RankedQueueStats.Where(s => s.Puuid == puuid).ExecuteDeleteAsync(ct);
        _context.RankedQueueStats.AddRange(stats);
        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        _context.ChangeTracker.Clear();
    }
}
