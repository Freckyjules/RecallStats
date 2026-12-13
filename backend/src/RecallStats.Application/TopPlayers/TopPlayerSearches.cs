using System.Collections.Concurrent;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.TopPlayers;

/// <summary>Recherches demandées par les écrans, et listes de parties en cours de lecture, gardées en mémoire.</summary>
/// <remarks>Partagé par toutes les requêtes et par la tâche de fond ; les parties trouvées, elles, sont dans la base.</remarks>
public class TopPlayerSearches
{
    // Une recherche continue après la fermeture de l'écran, pour que les objets soient prêts à la prochaine ouverture.
    private static readonly TimeSpan _lifetime = TimeSpan.FromHours(6);

    private readonly object _lock;
    private readonly List<SearchedMatchup> _matchups;
    private readonly ConcurrentDictionary<string, TopPlayerMatchList> _lists;
    private readonly ConcurrentDictionary<string, bool> _answers;
    private readonly ConcurrentDictionary<string, DateTimeOffset> _emptyLadders;

    /// <summary>Indique que Riot n'a répondu à la dernière demande d'aucun serveur.</summary>
    public bool IsPaused => !_answers.IsEmpty && _answers.Values.All(answered => !answered);

    /// <summary>Initialise un suivi sans recherche.</summary>
    public TopPlayerSearches()
    {
        _lock = new object();
        _matchups = new List<SearchedMatchup>();
        _lists = new ConcurrentDictionary<string, TopPlayerMatchList>();
        _answers = new ConcurrentDictionary<string, bool>();
        _emptyLadders = new ConcurrentDictionary<string, DateTimeOffset>();
    }

    /// <summary>Demande une recherche, ou la fait passer devant les autres si elle existe déjà.</summary>
    /// <param name="championId">Champion joué.</param>
    /// <param name="championKey">Son numéro Riot.</param>
    /// <param name="opponentId">Champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="now">Le moment présent.</param>
    /// <returns>La recherche.</returns>
    public SearchedMatchup Request(string championId, int championKey, string opponentId, LaneRole role, DateTimeOffset now)
    {
        lock (_lock)
        {
            SearchedMatchup? matchup = _matchups.Find(m => m.ChampionId == championId && m.ChampionKey == championKey && m.OpponentId == opponentId && m.Role == role);
            if (matchup is null)
            {
                matchup = new SearchedMatchup(championId, championKey, opponentId, role);
                _matchups.Add(matchup);
            }

            matchup.RequestedAt = now;
            return matchup;
        }
    }

    /// <summary>Recherches à faire avancer sur un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="now">Le moment présent.</param>
    /// <returns>Les recherches, la dernière demandée en premier.</returns>
    public IReadOnlyList<SearchedMatchup> Pending(string region, DateTimeOffset now)
    {
        lock (_lock)
        {
            _matchups.RemoveAll(m => now - m.RequestedAt > _lifetime);
            return _matchups.Where(m => !m.IsDone(region, now)).OrderByDescending(m => m.RequestedAt).ToList();
        }
    }

    /// <summary>Note qu'une recherche a tout lu sur un serveur.</summary>
    /// <param name="matchup">La recherche.</param>
    /// <param name="region">Le serveur.</param>
    /// <param name="until">Moment où il faudra revérifier.</param>
    public void MarkDone(SearchedMatchup matchup, string region, DateTimeOffset until)
    {
        lock (_lock)
        {
            matchup.MarkDone(region, until);
        }
    }

    /// <summary>Indique qu'une recherche a tout lu sur tous les serveurs.</summary>
    /// <param name="matchup">La recherche.</param>
    /// <param name="now">Le moment présent.</param>
    /// <returns><c>true</c> si elle est terminée.</returns>
    public bool IsDone(SearchedMatchup matchup, DateTimeOffset now)
    {
        lock (_lock)
        {
            return TopPlayerRules.Regions.All(region => matchup.IsDone(region, now));
        }
    }

    /// <summary>Liste de parties d'un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <returns>La liste, ou <c>null</c> si elle n'a pas été demandée depuis le lancement.</returns>
    public TopPlayerMatchList? FindList(string puuid) => _lists.GetValueOrDefault(puuid);

    /// <summary>Garde la liste de parties d'un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="list">La liste.</param>
    public void SetList(string puuid, TopPlayerMatchList list) => _lists[puuid] = list;

    /// <summary>Note si Riot a répondu à la dernière demande d'un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="answered"><c>true</c> s'il a répondu.</param>
    public void ReportAnswer(string region, bool answered) => _answers[region] = answered;

    /// <summary>Dernière fois que le classement d'un serveur était vide, comme au tout début d'une saison.</summary>
    /// <param name="region">Le serveur.</param>
    /// <returns>Le moment, ou <c>null</c> si ce n'est jamais arrivé depuis le lancement.</returns>
    public DateTimeOffset? EmptyLadderAt(string region) => _emptyLadders.TryGetValue(region, out DateTimeOffset at) ? at : null;

    /// <summary>Note que le classement d'un serveur est vide.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="at">Le moment.</param>
    public void ReportEmptyLadder(string region, DateTimeOffset at) => _emptyLadders[region] = at;
}
