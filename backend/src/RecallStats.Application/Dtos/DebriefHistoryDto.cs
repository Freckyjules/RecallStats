namespace RecallStats.Application.Dtos;

/// <summary>Historique d'un matchup : nombre de débriefs, résultats et moyenne de chaque critère.</summary>
public class DebriefHistoryDto
{
    private int _count;
    private int _wins;
    private int _losses;
    private List<DebriefAverageDto> _averages;

    /// <summary>Nombre de débriefs déjà enregistrés sur le matchup.</summary>
    public int Count
    {
        get { return _count; }
        set { _count = value; }
    }

    /// <summary>Victoires parmi ces débriefs.</summary>
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Défaites parmi ces débriefs.</summary>
    public int Losses
    {
        get { return _losses; }
        set { _losses = value; }
    }

    /// <summary>Moyenne de chaque critère, dans l'ordre de l'écran.</summary>
    public List<DebriefAverageDto> Averages
    {
        get { return _averages; }
        set { _averages = value; }
    }

    /// <summary>Initialise un historique vide.</summary>
    public DebriefHistoryDto()
    {
        _count = 0;
        _wins = 0;
        _losses = 0;
        _averages = new List<DebriefAverageDto>();
    }
}
