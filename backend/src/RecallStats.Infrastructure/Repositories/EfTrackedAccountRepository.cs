using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;

namespace RecallStats.Infrastructure.Repositories;

/// <summary>Stockage du compte suivi dans la base SQLite locale.</summary>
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
        return await _context.TrackedAccounts.AsNoTracking().OrderBy(a => a.Id).FirstOrDefaultAsync(ct);
    }

    /// <inheritdoc />
    public async Task ReplaceAsync(TrackedAccount account, CancellationToken ct)
    {
        // Suppression et ajout dans une même transaction : on ne doit jamais se retrouver sans compte, ni avec deux.
        await using IDbContextTransaction transaction = await _context.Database.BeginTransactionAsync(ct);
        await _context.TrackedAccounts.ExecuteDeleteAsync(ct);
        _context.TrackedAccounts.Add(account);
        await _context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}
