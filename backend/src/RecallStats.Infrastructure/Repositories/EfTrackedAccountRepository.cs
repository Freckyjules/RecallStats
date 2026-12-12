using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage des joueurs suivis dans la base SQLite.</summary>
public class EfTrackedAccountRepository : ITrackedAccountRepository
{
    private readonly RecallStatsDbContext _context;

    /// <summary>Initialise le dépôt avec le contexte de la base locale.</summary>
    /// <param name="context">Le contexte de la base locale.</param>
    public EfTrackedAccountRepository(RecallStatsDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<TrackedAccount?> GetAsync(CancellationToken ct)
    {
        return await _context.TrackedAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.IsCurrent, ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TrackedAccount>> GetAllAsync(CancellationToken ct)
    {
        return await _context.TrackedAccounts.AsNoTracking().OrderBy(a => a.Id).ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetCurrentAsync(TrackedAccount account, CancellationToken ct)
    {
        // Tout change dans une même transaction : on ne doit jamais se retrouver sans compte affiché, ni avec deux.
        await using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync(ct);
        await _context.TrackedAccounts.Where(a => a.IsCurrent).ExecuteUpdateAsync(set => set.SetProperty(a => a.IsCurrent, false), ct);

        TrackedAccount? known = await _context.TrackedAccounts.FirstOrDefaultAsync(a => a.Puuid == account.Puuid, ct);
        if (known is null)
        {
            known = new TrackedAccount { Puuid = account.Puuid, TrackedAt = account.TrackedAt };
            _context.TrackedAccounts.Add(known);
        }

        // Un joueur peut changer de nom ou de serveur : le PUUID, lui, reste le même.
        known.GameName = account.GameName;
        known.TagLine = account.TagLine;
        known.Region = account.Region;
        known.IsCurrent = true;
        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task ChangePuuidAsync(string previousPuuid, string newPuuid, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync(ct);

        // Ce qui existe déjà sous le nouveau PUUID est le plus récent : l'ancien double est retiré avant de déplacer le reste.
        await _context.PlayedMatches
            .Where(m => m.Puuid == previousPuuid && _context.PlayedMatches.Any(n => n.Puuid == newPuuid && n.MatchId == m.MatchId))
            .ExecuteDeleteAsync(ct);
        await _context.RankedQueueStats
            .Where(s => s.Puuid == previousPuuid && _context.RankedQueueStats.Any(n => n.Puuid == newPuuid && n.Queue == s.Queue))
            .ExecuteDeleteAsync(ct);

        // Une note n'est jamais supprimée : si la partie en a déjà une autre, celle-ci devient une note libre.
        await _context.MatchupNotes
            .Where(n => n.Puuid == previousPuuid && n.MatchId != null && _context.MatchupNotes.Any(o => o.Puuid == newPuuid && o.MatchId == n.MatchId))
            .ExecuteUpdateAsync(set => set.SetProperty(n => n.MatchId, (string?)null), ct);

        bool wasCurrent = await _context.TrackedAccounts.AnyAsync(a => a.Puuid == previousPuuid && a.IsCurrent, ct);
        await _context.TrackedAccounts
            .Where(a => a.Puuid == previousPuuid && _context.TrackedAccounts.Any(n => n.Puuid == newPuuid))
            .ExecuteDeleteAsync(ct);

        await _context.PlayedMatches.Where(m => m.Puuid == previousPuuid).ExecuteUpdateAsync(set => set.SetProperty(m => m.Puuid, newPuuid), ct);
        await _context.RankedQueueStats.Where(s => s.Puuid == previousPuuid).ExecuteUpdateAsync(set => set.SetProperty(s => s.Puuid, newPuuid), ct);
        await _context.RankSnapshots.Where(s => s.Puuid == previousPuuid).ExecuteUpdateAsync(set => set.SetProperty(s => s.Puuid, newPuuid), ct);
        await _context.MatchupNotes.Where(n => n.Puuid == previousPuuid).ExecuteUpdateAsync(set => set.SetProperty(n => n.Puuid, newPuuid), ct);
        await _context.TrackedAccounts.Where(a => a.Puuid == previousPuuid).ExecuteUpdateAsync(set => set.SetProperty(a => a.Puuid, newPuuid), ct);
        if (wasCurrent)
        {
            await _context.TrackedAccounts.Where(a => a.Puuid == newPuuid).ExecuteUpdateAsync(set => set.SetProperty(a => a.IsCurrent, true), ct);
        }

        await transaction.CommitAsync(ct);
    }
}
