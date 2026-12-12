namespace RecallStats.Application.PlayerStats;

/// <summary>Verrou partagé par toutes les requêtes : une seule mise à jour à la fois, sinon deux requêtes enregistreraient les mêmes parties.</summary>
public class PlayerStatsRefreshLock
{
    private readonly SemaphoreSlim _semaphore;

    /// <summary>Le sémaphore à un seul jeton qui protège la mise à jour.</summary>
    public SemaphoreSlim Semaphore
    {
        get { return _semaphore; }
    }

    /// <summary>Initialise un verrou libre.</summary>
    public PlayerStatsRefreshLock()
    {
        _semaphore = new SemaphoreSlim(1, 1);
    }
}
