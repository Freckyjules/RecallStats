using RecallStats.Domain.Enums;

namespace RecallStats.Application.TopPlayers;

/// <summary>Matchup dont on cherche les parties, et où en est la recherche.</summary>
public class SearchedMatchup
{
    // L'écran redemande le matchup toutes les 4 secondes pendant la recherche, et chaque minute une fois tout trouvé.
    private static readonly TimeSpan _watchedPeriod = TimeSpan.FromMinutes(2);

    private readonly string _championId;
    private readonly int _championKey;
    private readonly string _opponentId;
    private readonly LaneRole _role;
    private readonly Dictionary<string, DateTimeOffset> _doneUntil;
    private DateTimeOffset _requestedAt;
    private DateTimeOffset _savedAt;
    private int _games;

    /// <summary>Champion joué par les spécialistes.</summary>
    public string ChampionId
    {
        get { return _championId; }
    }

    /// <summary>Numéro Riot de ce champion.</summary>
    public int ChampionKey
    {
        get { return _championKey; }
    }

    /// <summary>Champion adverse.</summary>
    public string OpponentId
    {
        get { return _opponentId; }
    }

    /// <summary>Rôle.</summary>
    public LaneRole Role
    {
        get { return _role; }
    }

    /// <summary>Dernière fois que le matchup a été demandé.</summary>
    public DateTimeOffset RequestedAt
    {
        get { return _requestedAt; }
        set { _requestedAt = value; }
    }

    /// <summary>Dernière demande enregistrée dans la base.</summary>
    public DateTimeOffset SavedAt
    {
        get { return _savedAt; }
        set { _savedAt = value; }
    }

    /// <summary>Nombre de parties trouvées à la dernière étape ; 0 tant que la recherche n'a pas avancé depuis le lancement.</summary>
    public int Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Initialise une recherche qui n'a pas commencé.</summary>
    /// <param name="championId">Champion joué.</param>
    /// <param name="championKey">Son numéro Riot.</param>
    /// <param name="opponentId">Champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    public SearchedMatchup(string championId, int championKey, string opponentId, LaneRole role)
    {
        _championId = championId;
        _championKey = championKey;
        _opponentId = opponentId;
        _role = role;
        _doneUntil = new Dictionary<string, DateTimeOffset>();
        _requestedAt = DateTimeOffset.MinValue;
        _savedAt = DateTimeOffset.MinValue;
        _games = 0;
    }

    /// <summary>Indique que le matchup est affiché à l'écran en ce moment.</summary>
    /// <param name="now">Le moment présent.</param>
    /// <returns><c>true</c> si un écran vient de le demander.</returns>
    public bool IsWatched(DateTimeOffset now) => now - _requestedAt < _watchedPeriod;

    /// <summary>Indique que tout a été lu sur un serveur, jusqu'à la prochaine vérification.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="now">Le moment présent.</param>
    /// <returns><c>true</c> s'il n'y a rien à chercher.</returns>
    public bool IsDone(string region, DateTimeOffset now) => _doneUntil.TryGetValue(region, out DateTimeOffset until) && now < until;

    /// <summary>Note que tout a été lu sur un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="until">Moment où il faudra revérifier.</param>
    public void MarkDone(string region, DateTimeOffset until) => _doneUntil[region] = until;
}
