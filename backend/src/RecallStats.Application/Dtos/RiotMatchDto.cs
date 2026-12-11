using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Partie classée lue chez Riot, vue depuis un joueur.</summary>
public class RiotMatchDto
{
    private string _matchId;
    private RankedQueue _queue;
    private DateTimeOffset _gameEndAt;
    private bool _win;
    private bool _isRemake;
    private string _role;
    private string _championName;

    /// <summary>Identifiant de la partie chez Riot.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>File de la partie.</summary>
    public RankedQueue Queue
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

    /// <summary>Rôle joué, au format Riot (ex. <c>MIDDLE</c>).</summary>
    public string Role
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

    /// <summary>Initialise une partie vide.</summary>
    public RiotMatchDto()
    {
        _matchId = string.Empty;
        _queue = RankedQueue.SoloDuo;
        _gameEndAt = DateTimeOffset.MinValue;
        _win = false;
        _isRemake = false;
        _role = string.Empty;
        _championName = string.Empty;
    }
}
