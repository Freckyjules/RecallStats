using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Stockage en mémoire des joueurs suivis.</summary>
public class FakeTrackedAccountRepository : ITrackedAccountRepository
{
    private readonly List<TrackedAccount> _accounts;

    /// <summary>Joueurs suivis, dans l'ordre où ils ont été déclarés.</summary>
    public List<TrackedAccount> Accounts
    {
        get { return _accounts; }
    }

    /// <summary>Initialise un dépôt vide.</summary>
    public FakeTrackedAccountRepository()
    {
        _accounts = new List<TrackedAccount>();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TrackedAccount>> GetAllAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<TrackedAccount>>(_accounts.ToList());

    /// <inheritdoc />
    public Task ChangePuuidAsync(string previousPuuid, string newPuuid, CancellationToken ct)
    {
        foreach (TrackedAccount account in _accounts.Where(a => a.Puuid == previousPuuid))
        {
            account.Puuid = newPuuid;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SaveAsync(TrackedAccount account, CancellationToken ct)
    {
        _accounts.RemoveAll(a => a.Puuid == account.Puuid);
        _accounts.Add(account);
        return Task.CompletedTask;
    }
}
