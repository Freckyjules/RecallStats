using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Compte les appels des deux dernières minutes par hôte : Riot limite chaque hôte séparément, à 100 appels sur cette durée.</summary>
/// <remarks>Partagé par tous les clients Riot.</remarks>
public class RiotCallBudget : IRiotCallBudget
{
    // Parties d'une région où aucun joueur suivi ne joue (la Corée, en général) : tout est disponible, à une petite marge près.
    private const int FreeMatchLimit = 95;

    // Parties d'une région utilisée par des joueurs suivis : ouvrir l'application demande une trentaine d'appels d'un coup, qui ne doivent jamais attendre.
    private const int SharedMatchLimit = 50;

    // Part gardée pour les objets des parties déjà trouvées : un matchup demandé pendant une longue recherche s'affiche sans attendre.
    private const double SearchShare = 0.7;

    // Part laissée à la lecture des parties Master et plus : moins que la recherche des spécialistes, qui passe donc devant.
    private const double SweepShare = 0.6;

    // Classement et champions : ouvrir l'application n'en demande que quelques-uns.
    private const int PlayerLimit = 85;

    // Un peu plus que les deux minutes de Riot, car ses compteurs ne démarrent pas au même instant que les nôtres.
    private static readonly TimeSpan _window = TimeSpan.FromSeconds(125);

    private readonly TimeProvider _timeProvider;
    private readonly object _lock;
    private readonly Dictionary<string, Queue<DateTimeOffset>> _calls;
    private readonly HashSet<string> _sharedHosts;

    /// <summary>Initialise un compteur à zéro.</summary>
    /// <param name="timeProvider">L'horloge.</param>
    public RiotCallBudget(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        _lock = new object();
        _calls = new Dictionary<string, Queue<DateTimeOffset>>();
        _sharedHosts = new HashSet<string>();
    }

    /// <summary>Note un appel envoyé à Riot.</summary>
    /// <param name="host">L'hôte appelé.</param>
    /// <param name="isPriority"><c>true</c> pour un appel qui sert un joueur suivi.</param>
    public void Record(string host, bool isPriority)
    {
        lock (_lock)
        {
            CallsTo(host).Enqueue(_timeProvider.GetUtcNow());
            if (isPriority)
            {
                _sharedHosts.Add(host);
            }
        }
    }

    /// <inheritdoc />
    public bool CanSearchMatches(string region) => HasMatchRoom(region, SearchShare);

    /// <inheritdoc />
    public bool CanSweepMatches(string region) => HasMatchRoom(region, SweepShare);

    /// <inheritdoc />
    public bool CanReadItems(string region) => HasMatchRoom(region, 1);

    /// <inheritdoc />
    public bool CanReadPlayers(string region)
    {
        lock (_lock)
        {
            return CallsTo(RiotRouting.PlatformHost(region).Host).Count < PlayerLimit;
        }
    }

    private bool HasMatchRoom(string region, double share)
    {
        string host = RiotRouting.MatchHost(region).Host;
        lock (_lock)
        {
            return CallsTo(host).Count < share * (_sharedHosts.Contains(host) ? SharedMatchLimit : FreeMatchLimit);
        }
    }

    // Appels encore comptés par Riot ; les plus vieux sont oubliés au passage.
    private Queue<DateTimeOffset> CallsTo(string host)
    {
        if (!_calls.TryGetValue(host, out Queue<DateTimeOffset>? calls))
        {
            calls = new Queue<DateTimeOffset>();
            _calls[host] = calls;
        }

        DateTimeOffset oldest = _timeProvider.GetUtcNow() - _window;
        while (calls.Count > 0 && calls.Peek() < oldest)
        {
            calls.Dequeue();
        }

        return calls;
    }
}
