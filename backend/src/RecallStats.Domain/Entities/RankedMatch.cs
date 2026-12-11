using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Partie classée déjà lue chez Riot, gardée en local pour ne pas la redemander.</summary>
public class RankedMatch
{
    private int _id;
    private string _matchId;
    private string _puuid;
    private RankedQueue _queue;
    private DateTimeOffset _gameEndAt;
    private bool _win;
    private bool _isRemake;
    private string _role;
    private string _championName;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant de la partie chez Riot (ex. <c>EUW1_7012345678</c>).</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Joueur dont la partie est enregistrée.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>File de la partie.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Fin de la partie, qui la range dans une période.</summary>
    public DateTimeOffset GameEndAt
    {
        get { return _gameEndAt; }
        set { _gameEndAt = value; }
    }

    /// <summary>Indique que le joueur a gagné.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Indique une partie annulée en remake, qui ne compte ni en victoire ni en défaite.</summary>
    public bool IsRemake
    {
        get { return _isRemake; }
        set { _isRemake = value; }
    }

    /// <summary>Rôle joué au lancement de la partie, au format Riot (ex. <c>MIDDLE</c>).</summary>
    public string Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Champion joué, au format Riot (ex. <c>Ahri</c>).</summary>
    public string ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public RankedMatch()
    {
        _id = 0;
        _matchId = string.Empty;
        _puuid = string.Empty;
        _queue = RankedQueue.SoloDuo;
        _gameEndAt = DateTimeOffset.MinValue;
        _win = false;
        _isRemake = false;
        _role = string.Empty;
        _championName = string.Empty;
    }
}
