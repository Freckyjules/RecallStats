using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des débriefs de partie dans la base SQLite locale.</summary>
public class EfGameDebriefRepository : IGameDebriefRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfGameDebriefRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<GameDebrief>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        return await _context.GameDebriefs.AsNoTracking()
            .Where(d => d.Puuid == puuid
                && d.Role == role
                && EF.Functions.Collate(d.ChampionId, "NOCASE") == championId
                && EF.Functions.Collate(d.OpponentId, "NOCASE") == opponentId)
            .OrderByDescending(d => d.OccurredAt)
            .ThenByDescending(d => d.Id)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<GameDebrief?> FindAsync(string puuid, string matchId, CancellationToken ct)
    {
        return await _context.GameDebriefs.AsNoTracking().FirstOrDefaultAsync(d => d.Puuid == puuid && d.MatchId == matchId, ct);
    }

    /// <inheritdoc />
    public async Task AddAsync(GameDebrief debrief, CancellationToken ct)
    {
        _context.GameDebriefs.Add(debrief);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }
}
