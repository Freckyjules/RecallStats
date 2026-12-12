using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Dépôt du compte suivi en mémoire, pour tester les services sans base.</summary>
public class FakeTrackedAccountRepository : ITrackedAccountRepository
{
    private readonly List<TrackedAccount> _others;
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
        _others = new List<TrackedAccount>();
        _account = null;
    }

    /// <inheritdoc />
    public Task<TrackedAccount?> GetAsync(CancellationToken ct) => Task.FromResult(_account);

    /// <inheritdoc />
    public Task<IReadOnlyList<TrackedAccount>> GetAllAsync(CancellationToken ct)
    {
        IReadOnlyList<TrackedAccount> all = _account is null ? _others.ToList() : _others.Append(_account).ToList();
        return Task.FromResult(all);
    }

    /// <inheritdoc />
    public Task ChangePuuidAsync(string previousPuuid, string newPuuid, CancellationToken ct)
    {
        foreach (TrackedAccount account in _others.Where(a => a.Puuid == previousPuuid))
        {
            account.Puuid = newPuuid;
        }

        if (_account?.Puuid == previousPuuid)
        {
            _account.Puuid = newPuuid;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SetCurrentAsync(TrackedAccount account, CancellationToken ct)
    {
        if (_account is not null && _account.Puuid != account.Puuid)
        {
            _others.Add(_account);
        }

        _others.RemoveAll(a => a.Puuid == account.Puuid);
        _account = account;
        return Task.CompletedTask;
    }
}
