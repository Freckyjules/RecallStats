namespace RecallStats.Application.Dtos;

/// <summary>Débrief d'une partie qui vient de se terminer (<c>GET /api/debriefs/{matchId}</c>).</summary>
public class DebriefDto
{
    private DebriefGameDto _game;
    private bool _isSaved;
    private DebriefRatingsDto? _savedRatings;
    private List<DebriefCriterionDto> _criteria;
    private DebriefHistoryDto _history;
    private List<PreviousDebriefDto> _previous;

    /// <summary>Résumé de la partie.</summary>
    public DebriefGameDto Game
    {
        get { return _game; }
        set { _game = value; }
    }

    /// <summary>Le débrief de cette partie est déjà enregistré.</summary>
    public bool IsSaved
    {
        get { return _isSaved; }
        set { _isSaved = value; }
    }

    /// <summary>Notes enregistrées pour cette partie ; <c>null</c> tant que le débrief n'est pas enregistré.</summary>
    public DebriefRatingsDto? SavedRatings
    {
        get { return _savedRatings; }
        set { _savedRatings = value; }
    }

    /// <summary>Critères de l'évaluation, dans l'ordre de l'écran.</summary>
    public List<DebriefCriterionDto> Criteria
    {
        get { return _criteria; }
        set { _criteria = value; }
    }

    /// <summary>Historique du matchup, calculé sur les débriefs déjà enregistrés.</summary>
    public DebriefHistoryDto History
    {
        get { return _history; }
        set { _history = value; }
    }

    /// <summary>Débriefs déjà enregistrés sur ce matchup, du plus récent au plus ancien.</summary>
    public List<PreviousDebriefDto> Previous
    {
        get { return _previous; }
        set { _previous = value; }
    }

    /// <summary>Initialise un débrief vide.</summary>
    public DebriefDto()
    {
        _game = new DebriefGameDto();
        _isSaved = false;
        _savedRatings = null;
        _criteria = new List<DebriefCriterionDto>();
        _history = new DebriefHistoryDto();
        _previous = new List<PreviousDebriefDto>();
    }
}
