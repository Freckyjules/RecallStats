namespace RecallStats.Application.Dtos;

/// <summary>Point de la courbe d'évolution du rang.</summary>
public class RankPointDto
{
    private DateTimeOffset _recordedAt;
    private DateOnly _date;
    private string _rankLabel;
    private int _leaguePoints;
    private int _score;
    private int? _leaguePointsChange;
    private bool? _win;
    private string? _championName;
    private bool _played;

    /// <summary>Moment du relevé.</summary>
    public DateTimeOffset RecordedAt
    {
        get { return _recordedAt; }
        set { _recordedAt = value; }
    }

    /// <summary>Jour du relevé, dans le fuseau du joueur.</summary>
    public DateOnly Date
    {
        get { return _date; }
        set { _date = value; }
    }

    /// <summary>Rang sans les LP (ex. « Or II »).</summary>
    public string RankLabel
    {
        get { return _rankLabel; }
        set { _rankLabel = value; }
    }

    /// <summary>LP au moment du relevé.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Hauteur du point sur l'échelle continue des rangs.</summary>
    public int Score
    {
        get { return _score; }
        set { _score = value; }
    }

    /// <summary>Gain ou perte de LP depuis le point précédent, d'une division à l'autre comprise ; <c>null</c> pour le premier point.</summary>
    public int? LeaguePointsChange
    {
        get { return _leaguePointsChange; }
        set { _leaguePointsChange = value; }
    }

    /// <summary>Résultat de la partie, en affichage par partie et s'il est connu.</summary>
    public bool? Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Champion joué, en affichage par partie et s'il est connu.</summary>
    public string? ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Indique si le joueur a joué ce jour-là ; un jour sans partie, en affichage par jour, reprend le rang de la veille.</summary>
    public bool Played
    {
        get { return _played; }
        set { _played = value; }
    }

    /// <summary>Initialise un point vide.</summary>
    public RankPointDto()
    {
        _recordedAt = DateTimeOffset.MinValue;
        _date = DateOnly.MinValue;
        _rankLabel = string.Empty;
        _leaguePoints = 0;
        _score = 0;
        _leaguePointsChange = null;
        _win = null;
        _championName = null;
        _played = true;
    }
}
