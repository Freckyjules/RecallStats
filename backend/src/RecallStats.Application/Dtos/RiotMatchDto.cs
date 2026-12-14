using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Partie lue chez Riot, vue depuis un joueur.</summary>
public class RiotMatchDto
{
    private string _matchId;
    private MatchQueue _queue;
    private DateTimeOffset _gameEndAt;
    private bool _win;
    private bool _isRemake;
    private LaneRole? _role;
    private string _championName;
    private string _opponentChampionName;
    private string _patch;
    private MatchDetails? _details;

    /// <summary>Identifiant de la partie chez Riot.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Type de partie.</summary>
    public MatchQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Fin de la partie.</summary>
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

    /// <summary>Indique une partie annulée en remake.</summary>
    public bool IsRemake
    {
        get { return _isRemake; }
        set { _isRemake = value; }
    }

    /// <summary>Rôle réellement joué, après les échanges de rôle ; <c>null</c> s'il est inconnu.</summary>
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

    /// <summary>Patch de la partie (ex. <c>16.24</c>).</summary>
    public string Patch
    {
        get { return _patch; }
        set { _patch = value; }
    }

    /// <summary>Détail de la partie ; <c>null</c> s'il n'a pas été lu.</summary>
    public MatchDetails? Details
    {
        get { return _details; }
        set { _details = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public RiotMatchDto()
    {
        _matchId = string.Empty;
        _queue = MatchQueue.SoloDuo;
        _gameEndAt = DateTimeOffset.MinValue;
        _win = false;
        _isRemake = false;
        _role = null;
        _championName = string.Empty;
        _opponentChampionName = string.Empty;
        _patch = string.Empty;
        _details = null;
    }
}
