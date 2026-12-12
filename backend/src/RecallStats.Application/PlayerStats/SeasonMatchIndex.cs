using RecallStats.Domain.Enums;

namespace RecallStats.Application.PlayerStats;

/// <summary>Liste en mémoire des parties de la saison annoncées par Riot, pour ne pas la redemander en entier à chaque étape de la synchronisation.</summary>
/// <remarks>Partagée par toutes les requêtes ; toujours manipulée sous <see cref="Semaphore"/>.</remarks>
public class SeasonMatchIndex
{
    private readonly SemaphoreSlim _semaphore;
    private readonly Dictionary<(string Puuid, MatchQueue Queue), List<string>> _ids;
    private readonly Dictionary<(string Puuid, MatchQueue Queue), DateTimeOffset> _listedAt;
    private readonly HashSet<string> _unreadable;

    /// <summary>Verrou à un jeton : une seule synchronisation à la fois.</summary>
    public SemaphoreSlim Semaphore
    {
        get { return _semaphore; }
    }

    /// <summary>Initialise une liste vide.</summary>
    public SeasonMatchIndex()
    {
        _semaphore = new SemaphoreSlim(1, 1);
        _ids = new Dictionary<(string Puuid, MatchQueue Queue), List<string>>();
        _listedAt = new Dictionary<(string Puuid, MatchQueue Queue), DateTimeOffset>();
        _unreadable = new HashSet<string>();
    }

    /// <summary>Dernière fois que les parties d'un type ont été demandées à Riot.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">Le type de partie.</param>
    /// <returns>Le moment, ou <c>null</c> si elles ne l'ont jamais été depuis le lancement.</returns>
    public DateTimeOffset? ListedAt(string puuid, MatchQueue queue) => _listedAt.TryGetValue((puuid, queue), out DateTimeOffset at) ? at : null;

    /// <summary>Ajoute en tête les parties annoncées par Riot, sans doublon.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">Le type de partie.</param>
    /// <param name="ids">Les identifiants, du plus récent au plus ancien.</param>
    /// <param name="listedAt">Moment de la demande.</param>
    public void Merge(string puuid, MatchQueue queue, IReadOnlyList<string> ids, DateTimeOffset listedAt)
    {
        _ids.TryGetValue((puuid, queue), out List<string>? previous);
        _ids[(puuid, queue)] = ids.Concat(previous ?? new List<string>()).Distinct().ToList();
        _listedAt[(puuid, queue)] = listedAt;
    }

    /// <summary>Écarte une partie que Riot annonce sans pouvoir la fournir, pour ne pas la redemander sans fin.</summary>
    /// <param name="matchId">Identifiant de la partie.</param>
    public void MarkUnreadable(string matchId) => _unreadable.Add(matchId);

    /// <summary>Parties de la saison annoncées pour un joueur, du plus récent au plus ancien, type par type.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <returns>Les identifiants lisibles.</returns>
    public List<string> Ids(string puuid)
    {
        return Enum.GetValues<MatchQueue>()
            .SelectMany(queue => _ids.TryGetValue((puuid, queue), out List<string>? ids) ? ids : new List<string>())
            .Where(id => !_unreadable.Contains(id))
            .ToList();
    }
}
