namespace RecallStats.Application.Dtos;

/// <summary>Débrief à enregistrer pour une partie qui vient de se terminer (<c>POST /api/debriefs</c>).</summary>
public class SaveDebriefRequestDto
{
    private string _matchId;
    private string? _keyPoint;
    private DebriefRatingsDto _ratings;

    /// <summary>Partie débriefée.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Point clé à retenir, gardé comme note du matchup ; facultatif.</summary>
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

    /// <summary>Initialise une demande vide.</summary>
    public SaveDebriefRequestDto()
    {
        _matchId = string.Empty;
        _keyPoint = null;
        _ratings = new DebriefRatingsDto();
    }
}
