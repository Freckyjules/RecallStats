namespace RecallStats.Application.Dtos;

/// <summary>Débrief déjà enregistré sur un matchup.</summary>
public class PreviousDebriefDto
{
    private string _matchId;
    private DateTimeOffset _gameEndAt;
    private bool _win;
    private string? _score;
    private string? _keyPoint;
    private DebriefRatingsDto _ratings;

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

    /// <summary>Résultat.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Score « tués / morts / assistances » ; <c>null</c> si Riot n'a pas donné le détail.</summary>
    public string? Score
    {
        get { return _score; }
        set { _score = value; }
    }

    /// <summary>Point clé à retenir écrit avec le débrief.</summary>
    public string? KeyPoint
    {
        get { return _keyPoint; }
        set { _keyPoint = value; }
    }

    /// <summary>Notes de chaque critère.</summary>
    public DebriefRatingsDto Ratings
    {
        get { return _ratings; }
        set { _ratings = value; }
    }

    /// <summary>Initialise un débrief vide.</summary>
    public PreviousDebriefDto()
    {
        _matchId = string.Empty;
        _gameEndAt = DateTimeOffset.MinValue;
        _win = false;
        _score = null;
        _keyPoint = null;
        _ratings = new DebriefRatingsDto();
    }
}
