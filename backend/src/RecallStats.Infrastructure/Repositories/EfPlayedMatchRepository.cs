using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des parties jouées dans la base SQLite locale.</summary>
public class EfPlayedMatchRepository : IPlayedMatchRepository
{
    // Partagé par toutes les requêtes : la vérification des doublons et l'ajout forment un tout,
    // sinon une mise à jour des stats et une synchronisation simultanées ajouteraient la même partie.
    private static readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfPlayedMatchRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlySet<string>> GetKnownIdsAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct)
    {
        List<string> known = await _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && matchIds.Contains(m.MatchId))
            .Select(m => m.MatchId)
            .ToListAsync(ct);
        return new HashSet<string>(known);
    }

    /// <inheritdoc />
    public async Task<PlayedMatch?> FindAsync(string puuid, string matchId, CancellationToken ct)
    {
        return await _context.PlayedMatches.AsNoTracking().FirstOrDefaultAsync(m => m.Puuid == puuid && m.MatchId == matchId, ct);
    }

    /// <inheritdoc />
    public async Task AddRangeAsync(IReadOnlyList<PlayedMatch> matches, CancellationToken ct)
    {
        await _writeLock.WaitAsync(ct);
        try
        {
            foreach (IGrouping<string, PlayedMatch> player in matches.GroupBy(m => m.Puuid))
            {
                IReadOnlySet<string> known = await GetKnownIdsAsync(player.Key, player.Select(m => m.MatchId).ToList(), ct);
                _context.PlayedMatches.AddRange(player.Where(m => !known.Contains(m.MatchId)));
            }

            await _context.SaveChangesAsync(ct);
            _context.ChangeTracker.Clear();
        }
        finally
        {
            _writeLock.Release();
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlayedMatch>> GetAsync(string puuid, MatchQueue? queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        return await _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && (queue == null || m.Queue == queue) && m.GameEndAt >= from && m.GameEndAt < to)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlayedMatch>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        // Riot n'écrit pas toujours un identifiant avec la même casse d'une API à l'autre (FiddleSticks, Fiddlesticks).
        return await _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid
                && m.Role == role
                && EF.Functions.Collate(m.ChampionName, "NOCASE") == championId
                && EF.Functions.Collate(m.OpponentChampionName, "NOCASE") == opponentId)
            .OrderByDescending(m => m.GameEndAt)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlayedMatch>> GetRecentAsync(string puuid, int count, CancellationToken ct)
    {
        return await LaneMatches(puuid)
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlayedMatch>> GetLatestAsync(string puuid, MatchQueue? queue, int count, CancellationToken ct)
    {
        return await _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && (queue == null || m.Queue == queue))
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlayedMatch>> GetLatestOfMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, int count, CancellationToken ct)
    {
        return await _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && m.ChampionName == championId && m.OpponentChampionName == opponentId && m.Role == role)
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetDetailsAsync(string puuid, string matchId, MatchDetails details, CancellationToken ct)
    {
        PlayedMatch match = await _context.PlayedMatches.SingleAsync(m => m.Puuid == puuid && m.MatchId == matchId, ct);
        match.Details = details;
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MatchupRecord>> GetMatchupRecordsAsync(string puuid, CancellationToken ct)
    {
        return await LaneMatches(puuid)
            .GroupBy(m => new { m.ChampionName, m.OpponentChampionName, m.Role })
            .Select(g => new MatchupRecord
            {
                ChampionId = g.Key.ChampionName,
                OpponentId = g.Key.OpponentChampionName,
                Role = g.Key.Role ?? LaneRole.Top,
                Games = g.Count(),
                Wins = g.Count(m => m.Win)
            })
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<int> CountLaneMatchesAsync(string puuid, bool withoutItemsOnly, CancellationToken ct)
    {
        return await LaneMatches(puuid).CountAsync(m => !withoutItemsOnly || m.PurchasedItems == null, ct);
    }

    /// <inheritdoc />
    public async Task<int> CountAsync(string puuid, CancellationToken ct)
    {
        return await _context.PlayedMatches.AsNoTracking().CountAsync(m => m.Puuid == puuid && !m.IsRemake, ct);
    }

    /// <inheritdoc />
    public async Task<string?> GetMostPlayedChampionAsync(string puuid, CancellationToken ct)
    {
        return await _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && !m.IsRemake && m.ChampionName != string.Empty)
            .GroupBy(m => m.ChampionName)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => g.Key)
            .FirstOrDefaultAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetIdsWithoutItemsAsync(string puuid, int count, CancellationToken ct)
    {
        return await LaneMatches(puuid)
            .Where(m => m.PurchasedItems == null)
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .Select(m => m.MatchId)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetPurchasedItemsAsync(string puuid, string matchId, IReadOnlyList<int> itemIds, CancellationToken ct)
    {
        PlayedMatch match = await _context.PlayedMatches.SingleAsync(m => m.Puuid == puuid && m.MatchId == matchId, ct);
        match.PurchasedItems = itemIds.ToList();
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlayedMatch>> GetWithoutLaneGapAsync(string puuid, int count, CancellationToken ct)
    {
        return await LaneMatches(puuid)
            .Where(m => !m.IsLaneGapRead)
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetLaneGapAsync(string puuid, string matchId, int? gap, CancellationToken ct)
    {
        PlayedMatch match = await _context.PlayedMatches.SingleAsync(m => m.Puuid == puuid && m.MatchId == matchId, ct);
        match.IsLaneGapRead = true;
        match.CreepScoreGapAt15 = gap;
        await _context.SaveChangesAsync(ct);
        _context.ChangeTracker.Clear();
    }

    private IQueryable<PlayedMatch> LaneMatches(string puuid)
    {
        return _context.PlayedMatches.AsNoTracking()
            .Where(m => m.Puuid == puuid && !m.IsRemake && m.Role != null && m.OpponentChampionName != string.Empty);
    }
}
