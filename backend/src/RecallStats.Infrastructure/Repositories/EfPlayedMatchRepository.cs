using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des parties classées dans la base SQLite locale.</summary>
public class EfRankedMatchRepository : IRankedMatchRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfRankedMatchRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlySet<string>> GetKnownIdsAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct)
    {
        List<string> known = await _context.RankedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && matchIds.Contains(m.MatchId))
            .Select(m => m.MatchId)
            .ToListAsync(ct);
        return new HashSet<string>(known);
    }

    /// <inheritdoc />
    public async Task<RankedMatch?> FindAsync(string puuid, string matchId, CancellationToken ct)
    {
        return await _context.RankedMatches.AsNoTracking().FirstOrDefaultAsync(m => m.Puuid == puuid && m.MatchId == matchId, ct);
    }

    /// <inheritdoc />
    public async Task AddRangeAsync(IReadOnlyList<RankedMatch> matches, CancellationToken ct)
    {
        _context.RankedMatches.AddRange(matches);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RankedMatch>> GetAsync(string puuid, RankedQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        return await _context.RankedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && m.Queue == queue && m.GameEndAt >= from && m.GameEndAt < to)
            .ToListAsync(ct);
    }
}
