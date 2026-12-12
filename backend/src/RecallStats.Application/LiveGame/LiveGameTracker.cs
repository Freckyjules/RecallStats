namespace RecallStats.Application.LiveGame;

/// <summary>Mémoire, pour chaque joueur, de sa partie en cours et de celle qui vient de se terminer ; partagée par toutes les requêtes.</summary>
/// <remarks>Volontairement pas enregistrée : après un redémarrage, une note s'écrit depuis la liste des dernières parties.</remarks>
public class LiveGameTracker
{
    // Le client en jeu peut manquer une réponse : on n'annonce la fin qu'après ce délai sans nouvelles.
    private static readonly TimeSpan _endDelay = TimeSpan.FromSeconds(12);

    // Deux débuts plus éloignés que cela désignent deux parties différentes (le temps de jeu se fige pendant une pause ou un chargement).
    private static readonly TimeSpan _startTolerance = TimeSpan.FromMinutes(5);

    private readonly Lock _lock;
    private readonly Dictionary<string, TrackedLiveGame> _current;
    private readonly Dictionary<string, TrackedLiveGame> _ended;

    /// <summary>Initialise une mémoire sans partie.</summary>
    public LiveGameTracker()
    {
        _lock = new Lock();
        _current = new Dictionary<string, TrackedLiveGame>();
        _ended = new Dictionary<string, TrackedLiveGame>();
    }

    /// <summary>Enregistre la partie annoncée par le client ; une nouvelle partie remplace la précédente du même joueur.</summary>
    /// <param name="observed">La partie vue à l'instant : compte, champion, rôle, début et équipe ennemie.</param>
    /// <param name="now">Moment présent.</param>
    /// <returns>La partie suivie, avec les choix déjà faits par le joueur.</returns>
    public TrackedLiveGame Observe(TrackedLiveGame observed, DateTimeOffset now)
    {
        lock (_lock)
        {
            TrackedLiveGame? current = _current.GetValueOrDefault(observed.Puuid);
            TrackedLiveGame? ended = _ended.GetValueOrDefault(observed.Puuid);
            TrackedLiveGame game = KnownOrNull(current, observed) ?? KnownOrNull(ended, observed) ?? observed;

            // Les rôles et l'équipe ennemie peuvent n'arriver qu'après quelques secondes ; un rôle choisi à la main est gardé.
            game.Role = observed.Role ?? game.Role;
            game.Enemies = observed.Enemies;
            game.LastSeenAt = now;
            _current[observed.Puuid] = game;
            _ended.Remove(observed.Puuid);
            return game;
        }
    }

    /// <summary>Signale que le client n'annonce plus la partie d'un joueur ; elle se termine après un court délai de grâce.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="now">Moment présent.</param>
    /// <returns>La partie encore considérée en cours, ou <c>null</c> si elle est terminée.</returns>
    public TrackedLiveGame? ObserveNothing(string puuid, DateTimeOffset now)
    {
        lock (_lock)
        {
            TrackedLiveGame? game = _current.GetValueOrDefault(puuid);
            if (game is not null && now - game.LastSeenAt >= _endDelay)
            {
                _ended[puuid] = game;
                _current.Remove(puuid);
                return null;
            }

            return game;
        }
    }

    /// <summary>Retient l'adversaire choisi à la main pour la partie en cours.</summary>
    /// <param name="puuid">Le compte suivi.</param>
    /// <param name="choose">Applique le choix à la partie, sous verrou.</param>
    /// <returns><c>false</c> si ce compte n'a pas de partie en cours.</returns>
    public bool Update(string puuid, Action<TrackedLiveGame> choose)
    {
        lock (_lock)
        {
            if (!_current.TryGetValue(puuid, out TrackedLiveGame? game))
            {
                return false;
            }

            choose(game);
            return true;
        }
    }

    /// <summary>Partie qui vient de se terminer pour un compte, si aucune autre n'a commencé et si la proposition n'a pas été écartée.</summary>
    /// <param name="puuid">Le compte suivi.</param>
    /// <returns>La partie terminée, ou <c>null</c>.</returns>
    public TrackedLiveGame? Ended(string puuid)
    {
        lock (_lock)
        {
            return _ended.GetValueOrDefault(puuid);
        }
    }

    /// <summary>Oublie la partie terminée d'un joueur : la note est écrite, ou la proposition est ignorée.</summary>
    /// <param name="puuid">Le joueur.</param>
    public void DismissEnded(string puuid)
    {
        lock (_lock)
        {
            _ended.Remove(puuid);
        }
    }

    /// <summary>Oublie les parties d'un joueur : celle qu'il joue n'a pas de matchup à suivre.</summary>
    /// <param name="puuid">Le joueur.</param>
    public void Clear(string puuid)
    {
        lock (_lock)
        {
            _current.Remove(puuid);
            _ended.Remove(puuid);
        }
    }

    // Rend la partie déjà connue si c'est bien celle qui est observée, sinon null.
    private static TrackedLiveGame? KnownOrNull(TrackedLiveGame? game, TrackedLiveGame observed)
    {
        bool isSame = game is not null
            && game.ChampionId == observed.ChampionId
            && (game.StartedAt - observed.StartedAt).Duration() < _startTolerance;
        return isSame ? game : null;
    }
}
