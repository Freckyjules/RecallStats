namespace RecallStats.Application.LiveGame;

/// <summary>Mémoire de la partie en cours et de celle qui vient de se terminer, partagée par toutes les requêtes.</summary>
/// <remarks>Volontairement pas enregistrée : après un redémarrage, une note s'écrit depuis la liste des dernières parties.</remarks>
public class LiveGameTracker
{
    // Le client en jeu peut manquer une réponse : on n'annonce la fin qu'après ce délai sans nouvelles.
    private static readonly TimeSpan _endDelay = TimeSpan.FromSeconds(12);

    // Deux débuts plus éloignés que cela désignent deux parties différentes (le temps de jeu se fige pendant une pause ou un chargement).
    private static readonly TimeSpan _startTolerance = TimeSpan.FromMinutes(5);

    private readonly Lock _lock;
    private TrackedLiveGame? _current;
    private TrackedLiveGame? _ended;

    /// <summary>Initialise une mémoire sans partie.</summary>
    public LiveGameTracker()
    {
        _lock = new Lock();
        _current = null;
        _ended = null;
    }

    /// <summary>Enregistre la partie annoncée par le client ; une nouvelle partie remplace la précédente.</summary>
    /// <param name="puuid">Compte qui joue.</param>
    /// <param name="championId">Champion joué.</param>
    /// <param name="startedAt">Début de la partie.</param>
    /// <param name="now">Moment présent.</param>
    /// <returns>La partie suivie.</returns>
    public TrackedLiveGame Observe(string puuid, string championId, DateTimeOffset startedAt, DateTimeOffset now)
    {
        lock (_lock)
        {
            TrackedLiveGame? known = IsSame(_current, puuid, championId, startedAt) ? _current : IsSame(_ended, puuid, championId, startedAt) ? _ended : null;
            _current = known ?? new TrackedLiveGame { Puuid = puuid, ChampionId = championId, StartedAt = startedAt };
            _current.LastSeenAt = now;
            _ended = null;
            return _current;
        }
    }

    /// <summary>Signale que le client n'annonce plus la partie ; elle se termine après un court délai de grâce.</summary>
    /// <param name="now">Moment présent.</param>
    /// <returns>La partie encore considérée en cours, ou <c>null</c> si elle est terminée.</returns>
    public TrackedLiveGame? ObserveNothing(DateTimeOffset now)
    {
        lock (_lock)
        {
            if (_current is not null && now - _current.LastSeenAt >= _endDelay)
            {
                _ended = _current;
                _current = null;
            }

            return _current;
        }
    }

    /// <summary>Partie qui vient de se terminer pour un compte, si aucune autre n'a commencé et si la proposition n'a pas été écartée.</summary>
    /// <param name="puuid">Le compte suivi.</param>
    /// <returns>La partie terminée, ou <c>null</c>.</returns>
    public TrackedLiveGame? Ended(string puuid)
    {
        lock (_lock)
        {
            return _ended?.Puuid == puuid ? _ended : null;
        }
    }

    /// <summary>Oublie la partie terminée : la note est écrite, ou la proposition est ignorée.</summary>
    public void DismissEnded()
    {
        lock (_lock)
        {
            _ended = null;
        }
    }

    /// <summary>Oublie tout : la partie en cours n'a pas de matchup à suivre.</summary>
    public void Clear()
    {
        lock (_lock)
        {
            _current = null;
            _ended = null;
        }
    }

    private static bool IsSame(TrackedLiveGame? game, string puuid, string championId, DateTimeOffset startedAt)
    {
        return game is not null
            && game.Puuid == puuid
            && game.ChampionId == championId
            && (game.StartedAt - startedAt).Duration() < _startTolerance;
    }
}
