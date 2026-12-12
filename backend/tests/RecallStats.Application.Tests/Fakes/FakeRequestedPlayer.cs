using RecallStats.Application.Interfaces;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Appareil en mémoire, qui affiche le joueur choisi par le test.</summary>
public class FakeRequestedPlayer : IRequestedPlayer
{
    private TrackedAccount? _account;

    /// <summary>Joueur affiché, <c>null</c> si l'appareil n'en a pas encore.</summary>
    public TrackedAccount? Account
    {
        get { return _account; }
        set { _account = value; }
    }

    /// <summary>Initialise un appareil sans joueur.</summary>
    public FakeRequestedPlayer()
    {
        _account = null;
    }

    /// <inheritdoc />
    public Task<TrackedAccount?> GetAsync(CancellationToken ct) => Task.FromResult(_account);
}
