using System.Collections.Concurrent;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.TopPlayers;

/// <summary>Recherches demandées par les écrans, et listes de parties en cours de lecture, gardées en mémoire.</summary>
/// <remarks>Partagé par toutes les requêtes et par la tâche de fond ; les parties trouvées, elles, sont dans la base.</remarks>
public class TopPlayerSearches
{
    // Une recherche continue jour et nuit après la fermeture de l'écran, tant que le matchup est ouvert de temps en temps.
    private static readonly TimeSpan _lifetime = TimeSpan.FromDays(30);

    // La date de la dernière demande sert à compter des jours : inutile de l'écrire à chaque rafraîchissement de l'écran.
    private static readonly TimeSpan _savePeriod = TimeSpan.FromHours(1);

    // Les spécialistes d'un champion changent peu, et les retrouver parcourt tous les joueurs d'un serveur.
    private static readonly TimeSpan _specialistsLifetime = TimeSpan.FromMinutes(1);

    private readonly object _lock;
    private readonly List<SearchedMatchup> _matchups;
    private readonly ConcurrentDictionary<string, TopPlayerMatchList> _lists;
    private readonly ConcurrentDictionary<string, bool> _answers;
    private readonly ConcurrentDictionary<string, DateTimeOffset> _emptyLadders;
    private readonly ConcurrentDictionary<string, TopPlayerLadder> _ladders;
    private readonly ConcurrentDictionary<(string Region, int ChampionKey), (DateTimeOffset ReadAt, IReadOnlyList<TopPlayer> Players)> _specialists;
    private bool _isRestored;

    /// <summary>Indique que les recherches enregistrées avant le lancement ont été reprises.</summary>
    public bool IsRestored
    {
        get { return _isRestored; }
    }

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
        _ladders = new ConcurrentDictionary<string, TopPlayerLadder>();
        _specialists = new ConcurrentDictionary<(string Region, int ChampionKey), (DateTimeOffset ReadAt, IReadOnlyList<TopPlayer> Players)>();
        _isRestored = false;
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
            SearchedMatchup matchup = FindOrAdd(championId, championKey, opponentId, role);
            matchup.RequestedAt = now;
            return matchup;
        }
    }

    /// <summary>Reprend les recherches enregistrées avant le lancement ; celles demandées depuis gardent leur date.</summary>
    /// <param name="saved">Les recherches enregistrées.</param>
    public void Restore(IReadOnlyList<TopPlayerSearch> saved)
    {
        lock (_lock)
        {
            foreach (TopPlayerSearch search in saved)
            {
                SearchedMatchup matchup = FindOrAdd(search.ChampionId, search.ChampionKey, search.OpponentId, search.Role);
                if (matchup.RequestedAt < search.RequestedAt)
                {
                    matchup.RequestedAt = search.RequestedAt;
                }
            }

            _isRestored = true;
        }
    }

    /// <summary>Indique si la dernière demande est à enregistrer, et la note comme telle.</summary>
    /// <param name="matchup">La recherche.</param>
    /// <returns><c>true</c> si l'appelant doit l'enregistrer.</returns>
    public bool MustSave(SearchedMatchup matchup)
    {
        lock (_lock)
        {
            if (matchup.RequestedAt - matchup.SavedAt < _savePeriod)
            {
                return false;
            }

            matchup.SavedAt = matchup.RequestedAt;
            return true;
        }
    }

    /// <summary>Recherches à faire avancer sur un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="now">Le moment présent.</param>
    /// <returns>Les recherches : celles affichées à l'écran d'abord, la dernière demandée en premier, puis celles qui ont le moins de parties.</returns>
    public IReadOnlyList<SearchedMatchup> Pending(string region, DateTimeOffset now)
    {
        lock (_lock)
        {
            _matchups.RemoveAll(m => now - m.RequestedAt > _lifetime);
            return _matchups
                .Where(m => !m.IsDone(region, now))
                .OrderByDescending(m => m.IsWatched(now))
                .ThenBy(m => m.IsWatched(now) ? 0 : m.Games)
                .ThenByDescending(m => m.RequestedAt)
                .ToList();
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

    /// <summary>Spécialistes d'un champion sur un serveur, lus il y a peu.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="championKey">Numéro Riot du champion.</param>
    /// <param name="now">Le moment présent.</param>
    /// <returns>Les joueurs, ou <c>null</c> s'il faut les relire.</returns>
    public IReadOnlyList<TopPlayer>? FindSpecialists(string region, int championKey, DateTimeOffset now)
    {
        bool isKnown = _specialists.TryGetValue((region, championKey), out (DateTimeOffset ReadAt, IReadOnlyList<TopPlayer> Players) read);
        return isKnown && now - read.ReadAt < _specialistsLifetime ? read.Players : null;
    }

    /// <summary>Garde les spécialistes d'un champion sur un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="championKey">Numéro Riot du champion.</param>
    /// <param name="players">Les joueurs.</param>
    /// <param name="now">Le moment présent.</param>
    public void SetSpecialists(string region, int championKey, IReadOnlyList<TopPlayer> players, DateTimeOffset now) => _specialists[(region, championKey)] = (now, players);

    /// <summary>Classement d'un serveur en cours de lecture.</summary>
    /// <param name="region">Le serveur.</param>
    /// <returns>Le classement, ou <c>null</c> si aucune lecture n'est en cours.</returns>
    public TopPlayerLadder? FindLadder(string region) => _ladders.GetValueOrDefault(region);

    /// <summary>Garde le classement en cours de lecture d'un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="ladder">Le classement, ou <c>null</c> une fois la lecture finie.</param>
    public void SetLadder(string region, TopPlayerLadder? ladder)
    {
        if (ladder is null)
        {
            _ladders.TryRemove(region, out _);
        }
        else
        {
            _ladders[region] = ladder;
        }
    }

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

    private SearchedMatchup FindOrAdd(string championId, int championKey, string opponentId, LaneRole role)
    {
        SearchedMatchup? matchup = _matchups.Find(m => m.ChampionId == championId && m.ChampionKey == championKey && m.OpponentId == opponentId && m.Role == role);
        if (matchup is null)
        {
            matchup = new SearchedMatchup(championId, championKey, opponentId, role);
            _matchups.Add(matchup);
        }

        return matchup;
    }
}
