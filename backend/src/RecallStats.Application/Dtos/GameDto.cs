using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Partie de la liste.</summary>
public class GameDto
{
    private string _matchId;
    private DateTimeOffset _gameEndAt;
    private string _queueLabel;
    private bool _win;
    private bool _isRemake;
    private bool _hasLeaguePoints;
    private int? _leaguePointsChange;
    private ChampionDto _champion;
    private ChampionDto? _opponent;
    private LaneRole? _role;
    private GameDetailsDto? _details;

    /// <summary>Identifiant de la partie.</summary>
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

    /// <summary>Type de partie (ex. « Solo/Duo »).</summary>
    public string QueueLabel
    {
        get { return _queueLabel; }
        set { _queueLabel = value; }
    }

    /// <summary>Indique une victoire.</summary>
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

    /// <summary>Indique que la partie compte pour le classement : sa ligne de LP est affichée.</summary>
    public bool HasLeaguePoints
    {
        get { return _hasLeaguePoints; }
        set { _hasLeaguePoints = value; }
    }

    /// <summary>LP gagnés ou perdus ; <c>null</c> s'ils sont inconnus.</summary>
    public int? LeaguePointsChange
    {
        get { return _leaguePointsChange; }
        set { _leaguePointsChange = value; }
    }

    /// <summary>Champion joué.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Champion ennemi du même rôle ; <c>null</c> s'il est inconnu.</summary>
    public ChampionDto? Opponent
    {
        get { return _opponent; }
        set { _opponent = value; }
    }

    /// <summary>Rôle joué ; <c>null</c> s'il est inconnu.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Détail de la partie ; <c>null</c> s'il n'a pas pu être lu.</summary>
    public GameDetailsDto? Details
    {
        get { return _details; }
        set { _details = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public GameDto()
    {
        _matchId = string.Empty;
        _gameEndAt = DateTimeOffset.MinValue;
        _queueLabel = string.Empty;
        _win = false;
        _isRemake = false;
        _hasLeaguePoints = false;
        _leaguePointsChange = null;
        _champion = new ChampionDto();
        _opponent = null;
        _role = null;
        _details = null;
    }
}
