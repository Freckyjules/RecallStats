using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des recherches demandées dans la base SQLite.</summary>
public class EfTopPlayerSearchRepository : ITopPlayerSearchRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base.</summary>
    /// <param name="context">Le contexte de la base.</param>
    public EfTopPlayerSearchRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TopPlayerSearch>> GetAllAsync(CancellationToken ct) => await _context.TopPlayerSearches.AsNoTracking().ToListAsync(ct);

    /// <inheritdoc />
    public async Task SaveAsync(TopPlayerSearch search, CancellationToken ct)
    {
        TopPlayerSearch? known = await _context.TopPlayerSearches
            .SingleOrDefaultAsync(s => s.ChampionId == search.ChampionId && s.OpponentId == search.OpponentId && s.Role == search.Role, ct);
        if (known is null)
        {
            _context.TopPlayerSearches.Add(search);
        }
        else
        {
            known.ChampionKey = search.ChampionKey;
            known.RequestedAt = search.RequestedAt;
        }

        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }
}
