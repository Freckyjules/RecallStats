using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Débrief d'une partie : les notes de chaque phase, rattachées au matchup et au compte qui a joué.</summary>
public class GameDebrief
{
    private int _id;
    private string _puuid;
    private string _matchId;
    private string _championId;
    private string _opponentId;
    private LaneRole _role;
    private DateTimeOffset _occurredAt;
    private bool _win;
    private DebriefRatings _ratings;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Compte qui a joué la partie.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Partie débriefée, une seule fois par compte.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Champion du joueur, identifiant Riot.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Champion adverse, identifiant Riot.</summary>
    public string OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Rôle joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Fin de la partie.</summary>
    public DateTimeOffset OccurredAt
    {
        get { return _occurredAt; }
        set { _occurredAt = value; }
    }

    /// <summary>Résultat de la partie.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Notes de chaque critère.</summary>
    public DebriefRatings Ratings
    {
        get { return _ratings; }
        set { _ratings = value; }
    }

    /// <summary>Initialise un débrief vide.</summary>
    public GameDebrief()
    {
        _id = 0;
        _puuid = string.Empty;
        _matchId = string.Empty;
        _championId = string.Empty;
        _opponentId = string.Empty;
        _role = LaneRole.Top;
        _occurredAt = DateTimeOffset.MinValue;
        _win = false;
        _ratings = new DebriefRatings();
    }
}
