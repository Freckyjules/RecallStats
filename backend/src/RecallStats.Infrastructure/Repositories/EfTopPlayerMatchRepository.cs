using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des parties des meilleurs joueurs dans la base SQLite.</summary>
public class EfTopPlayerMatchRepository : ITopPlayerMatchRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base.</summary>
    /// <param name="context">Le contexte de la base.</param>
    public EfTopPlayerMatchRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TopPlayerMatch>> GetReadAsync(string puuid, CancellationToken ct)
    {
        return await _context.TopPlayerMatches.AsNoTracking().Where(m => m.Puuid == puuid).ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task AddAsync(TopPlayerMatch match, CancellationToken ct)
    {
        _context.TopPlayerMatches.Add(match);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TopPlayerMatch>> GetMatchupAsync(string championId, string opponentId, LaneRole role, IReadOnlyList<string> patches, CancellationToken ct)
    {
        return await _context.TopPlayerMatches.AsNoTracking()
            .Where(m => m.ChampionName == championId && m.OpponentChampionName == opponentId && m.Role == role && !m.IsRemake && patches.Contains(m.Patch))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetPurchasedItemsAsync(int id, IReadOnlyList<int> itemIds, CancellationToken ct)
    {
        TopPlayerMatch match = await _context.TopPlayerMatches.SingleAsync(m => m.Id == id, ct);
        match.PurchasedItems = itemIds.ToList();
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task MarkSpecialistGamesAsync(string puuid, CancellationToken ct)
    {
        await _context.TopPlayerMatches
            .Where(m => m.Puuid == puuid && !m.IsSpecialistGame)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.IsSpecialistGame, true), ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetUnsweptAsync(IReadOnlyList<string> matchIds, CancellationToken ct)
    {
        HashSet<string> swept = (await _context.SweptMatches.AsNoTracking()
            .Where(m => matchIds.Contains(m.MatchId))
            .Select(m => m.MatchId)
            .ToListAsync(ct)).ToHashSet();
        return matchIds.Where(id => !swept.Contains(id)).ToList();
    }

    /// <inheritdoc />
    public async Task AddSweptAsync(SweptMatch match, IReadOnlyList<TopPlayerMatch> games, CancellationToken ct)
    {
        List<string> puuids = games.Select(g => g.Puuid).ToList();
        Dictionary<string, TopPlayerMatch> known = await _context.TopPlayerMatches
            .Where(m => m.MatchId == match.MatchId && puuids.Contains(m.Puuid))
            .ToDictionaryAsync(m => m.Puuid, ct);
        foreach (TopPlayerMatch game in games)
        {
            if (known.TryGetValue(game.Puuid, out TopPlayerMatch? existing))
            {
                existing.IsMasterGame = true;
            }
            else
            {
                _context.TopPlayerMatches.Add(game);
            }
        }

        _context.SweptMatches.Add(match);
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task DeleteOtherPatchesAsync(IReadOnlyList<string> patches, CancellationToken ct)
    {
        await _context.TopPlayerMatches.Where(m => !patches.Contains(m.Patch)).ExecuteDeleteAsync(ct);
        await _context.SweptMatches.Where(m => !patches.Contains(m.Patch)).ExecuteDeleteAsync(ct);
    }
}
