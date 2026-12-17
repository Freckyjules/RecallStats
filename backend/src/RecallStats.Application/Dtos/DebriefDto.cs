namespace RecallStats.Application.Dtos;

/// <summary>Débrief d'une partie qui vient de se terminer (<c>GET /api/debriefs/{matchId}</c>).</summary>
public class DebriefDto
{
    private DebriefGameDto _game;
    private bool _isSaved;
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
        _previous = new List<PreviousDebriefDto>();
    }
}
