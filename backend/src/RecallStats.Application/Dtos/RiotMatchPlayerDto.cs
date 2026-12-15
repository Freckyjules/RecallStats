using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Une partie vue par l'un de ses dix joueurs.</summary>
public class RiotMatchPlayerDto
{
    private string _puuid;
    private MatchQueue _queue;
    private string _patch;
    private bool _win;
    private bool _isRemake;
    private LaneRole? _role;
    private string _championName;
    private string _opponentChampionName;

    /// <summary>Identifiant Riot du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>File de la partie.</summary>
    public MatchQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Patch de la partie (ex. <c>16.24</c>).</summary>
    public string Patch
    {
        get { return _patch; }
        set { _patch = value; }
    }

    /// <summary>Indique si le joueur a gagné.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Indique une partie abandonnée dans les premières minutes.</summary>
    public bool IsRemake
    {
        get { return _isRemake; }
        set { _isRemake = value; }
    }

    /// <summary>Rôle réellement joué ; <c>null</c> s'il est inconnu.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Champion joué, au format Riot.</summary>
    public string ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Champion ennemi du même rôle, au format Riot ; vide s'il est inconnu.</summary>
    public string OpponentChampionName
    {
        get { return _opponentChampionName; }
        set { _opponentChampionName = value; }
    }

    /// <summary>Initialise un joueur vide.</summary>
    public RiotMatchPlayerDto()
    {
        _puuid = string.Empty;
        _queue = MatchQueue.SoloDuo;
        _patch = string.Empty;
        _win = false;
        _isRemake = false;
        _role = null;
        _championName = string.Empty;
        _opponentChampionName = string.Empty;
    }
}
