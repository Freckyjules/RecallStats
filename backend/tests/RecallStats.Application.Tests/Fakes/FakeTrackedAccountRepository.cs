using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Dépôt du compte suivi en mémoire, pour tester les services sans base.</summary>
public class FakeTrackedAccountRepository : ITrackedAccountRepository
{
    private TrackedAccount? _account;

    /// <summary>Compte actuellement stocké, <c>null</c> si aucun.</summary>
    public TrackedAccount? Account
    {
        get { return _account; }
        set { _account = value; }
    }

    /// <summary>Initialise un dépôt vide.</summary>
    public FakeTrackedAccountRepository()
    {
        _account = null;
    }

    /// <inheritdoc />
    public Task<TrackedAccount?> GetAsync(CancellationToken ct) => Task.FromResult(_account);

    /// <inheritdoc />
    public Task ReplaceAsync(TrackedAccount account, CancellationToken ct)
    {
        _account = account;
        return Task.CompletedTask;
    }
}
