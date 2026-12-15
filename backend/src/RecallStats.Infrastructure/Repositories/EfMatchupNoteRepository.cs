using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des notes de matchup dans la base SQLite locale.</summary>
public class EfMatchupNoteRepository : IMatchupNoteRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfMatchupNoteRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MatchupNote>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        return await _context.MatchupNotes.AsNoTracking()
            .Where(n => n.Puuid == puuid
                && n.Role == role
                && EF.Functions.Collate(n.ChampionId, "NOCASE") == championId
                && EF.Functions.Collate(n.OpponentId, "NOCASE") == opponentId)
            .OrderByDescending(n => n.OccurredAt)
            .ThenByDescending(n => n.Id)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MatchupNote>> GetAllAsync(string puuid, CancellationToken ct)
    {
        return await _context.MatchupNotes.AsNoTracking().Where(n => n.Puuid == puuid).ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MatchupNote>> GetByMatchesAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct)
    {
        return await _context.MatchupNotes.AsNoTracking()
            .Where(n => n.Puuid == puuid && n.MatchId != null && matchIds.Contains(n.MatchId))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<MatchupNote?> FindAsync(string puuid, int id, CancellationToken ct)
    {
        return await _context.MatchupNotes.AsNoTracking().FirstOrDefaultAsync(n => n.Puuid == puuid && n.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task AddAsync(MatchupNote note, CancellationToken ct)
    {
        _context.MatchupNotes.Add(note);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task UpdateTextAsync(int id, string text, CancellationToken ct)
    {
        await _context.MatchupNotes.Where(n => n.Id == id).ExecuteUpdateAsync(n => n.SetProperty(p => p.Text, text), ct);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        await _context.MatchupNotes.Where(n => n.Id == id).ExecuteDeleteAsync(ct);
    }
}
