using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des meilleurs joueurs dans la base SQLite.</summary>
public class EfTopPlayerRepository : ITopPlayerRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base.</summary>
    /// <param name="context">Le contexte de la base.</param>
    public EfTopPlayerRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<DateTimeOffset?> GetLastListedAtAsync(string region, CancellationToken ct)
    {
        // Un serveur est toujours lu en entier : n'importe lequel de ses joueurs porte la date.
        TopPlayer? player = await _context.TopPlayers.AsNoTracking().FirstOrDefaultAsync(p => p.Region == region, ct);
        return player?.ListedAt;
    }

    /// <inheritdoc />
    public async Task ReplaceAsync(string region, IReadOnlyList<TopPlayer> players, CancellationToken ct)
    {
        Dictionary<string, TopPlayer> known = await _context.TopPlayers.Where(p => p.Region == region).ToDictionaryAsync(p => p.Puuid, ct);
        foreach (TopPlayer player in players)
        {
            if (known.Remove(player.Puuid, out TopPlayer? existing))
            {
                existing.LeaguePoints = player.LeaguePoints;
                existing.IsMaster = player.IsMaster;
                existing.ListedAt = player.ListedAt;
            }
            else
            {
                _context.TopPlayers.Add(player);
            }
        }

        _context.TopPlayers.RemoveRange(known.Values);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TopPlayer>> GetToSurveyAsync(string region, DateTimeOffset surveyedBefore, int count, CancellationToken ct)
    {
        // SQLite range les valeurs absentes en premier : les joueurs jamais lus passent devant.
        return await _context.TopPlayers.AsNoTracking()
            .Where(p => p.Region == region && (p.SurveyedAt == null || p.SurveyedAt < surveyedBefore))
            .OrderBy(p => p.SurveyedAt)
            .ThenByDescending(p => p.LeaguePoints)
            .Take(count)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(IReadOnlyList<TopPlayer> players, CancellationToken ct)
    {
        _context.TopPlayers.UpdateRange(players);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TopPlayer>> GetSpecialistsAsync(string region, int championKey, CancellationToken ct)
    {
        List<TopPlayer> specialists = await _context.TopPlayers.AsNoTracking()
            .Where(p => p.Region == region && p.SpecialtyKeys.Contains(championKey))
            .ToListAsync(ct);
        return specialists.OrderBy(p => p.SpecialtyKeys.IndexOf(championKey)).ThenByDescending(p => p.LeaguePoints).ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetMasterPuuidsAsync(string region, CancellationToken ct)
    {
        return await _context.TopPlayers.AsNoTracking().Where(p => p.Region == region && p.IsMaster).Select(p => p.Puuid).ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<TopPlayer?> GetNextToReadAsync(string region, DateTimeOffset readBefore, CancellationToken ct)
    {
        // SQLite range les valeurs absentes en premier : les joueurs jamais lus passent devant.
        return await _context.TopPlayers.AsNoTracking()
            .Where(p => p.Region == region && p.IsMaster && (p.MatchesReadAt == null || p.MatchesReadAt < readBefore))
            .OrderBy(p => p.MatchesReadAt)
            .ThenByDescending(p => p.LeaguePoints)
            .FirstOrDefaultAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetMatchesReadAsync(int id, DateTimeOffset readAt, CancellationToken ct)
    {
        await _context.TopPlayers.Where(p => p.Id == id).ExecuteUpdateAsync(s => s.SetProperty(p => p.MatchesReadAt, readAt), ct);
    }

    /// <inheritdoc />
    public async Task<int> CountMastersAsync(bool readOnly, CancellationToken ct)
    {
        return await _context.TopPlayers.CountAsync(p => p.IsMaster && (!readOnly || p.MatchesReadAt != null), ct);
    }

    /// <inheritdoc />
    public async Task<int> CountAsync(bool neverSurveyedOnly, CancellationToken ct)
    {
        return await _context.TopPlayers.CountAsync(p => !neverSurveyedOnly || p.SurveyedAt == null, ct);
    }
}
