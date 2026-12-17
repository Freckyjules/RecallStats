using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Résumé de la partie en haut du débrief.</summary>
public class DebriefGameDto
{
    private string _matchId;
    private DateTimeOffset _gameEndAt;
    private string _queueLabel;
    private ChampionDto _champion;
    private ChampionDto _opponent;
    private LaneRole _role;
    private string _roleLabel;
    private bool _win;
    private int? _kills;
    private int? _deaths;
    private int? _assists;
    private int? _creepScore;
    private int? _opponentCreepScore;
    private int? _durationSeconds;
    private int? _leaguePointsChange;

    /// <summary>Partie débriefée.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Fin de la partie.</summary>
    public DateTimeOffset GameEndAt
    {
        get { return _gameEndAt; }
        set { _gameEndAt = value; }
    }

    /// <summary>File, en toutes lettres.</summary>
    public string QueueLabel
    {
        get { return _queueLabel; }
        set { _queueLabel = value; }
    }

    /// <summary>Champion joué.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Champion adverse de la lane.</summary>
    public ChampionDto Opponent
    {
        get { return _opponent; }
        set { _opponent = value; }
    }

    /// <summary>Rôle joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Rôle, en toutes lettres.</summary>
    public string RoleLabel
    {
        get { return _roleLabel; }
        set { _roleLabel = value; }
    }

    /// <summary>Résultat.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Ennemis tués ; <c>null</c> si Riot n'a pas donné le détail de la partie.</summary>
    public int? Kills
    {
        get { return _kills; }
        set { _kills = value; }
    }

    /// <summary>Morts.</summary>
    public int? Deaths
    {
        get { return _deaths; }
        set { _deaths = value; }
    }

    /// <summary>Assistances.</summary>
    public int? Assists
    {
        get { return _assists; }
        set { _assists = value; }
    }

    /// <summary>Sbires et monstres tués.</summary>
    public int? CreepScore
    {
        get { return _creepScore; }
        set { _creepScore = value; }
    }

    /// <summary>Sbires et monstres tués par l'adversaire ; <c>null</c> s'il n'est pas connu.</summary>
    public int? OpponentCreepScore
    {
        get { return _opponentCreepScore; }
        set { _opponentCreepScore = value; }
    }

    /// <summary>Durée de la partie, en secondes.</summary>
    public int? DurationSeconds
    {
        get { return _durationSeconds; }
        set { _durationSeconds = value; }
    }

    /// <summary>LP gagnés ou perdus ; <c>null</c> hors classée ou tant que le rang n'a pas été relevé.</summary>
    public int? LeaguePointsChange
    {
        get { return _leaguePointsChange; }
        set { _leaguePointsChange = value; }
    }

    /// <summary>Initialise un résumé vide.</summary>
    public DebriefGameDto()
    {
        _matchId = string.Empty;
        _gameEndAt = DateTimeOffset.MinValue;
        _queueLabel = string.Empty;
        _champion = new ChampionDto();
        _opponent = new ChampionDto();
        _role = LaneRole.Top;
        _roleLabel = string.Empty;
        _win = false;
        _kills = null;
        _deaths = null;
        _assists = null;
        _creepScore = null;
        _opponentCreepScore = null;
        _durationSeconds = null;
        _leaguePointsChange = null;
    }
}
