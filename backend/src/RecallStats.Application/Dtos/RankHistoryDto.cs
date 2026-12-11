using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Évolution du rang dans une file, prête à tracer.</summary>
public class RankHistoryDto
{
    private RankedQueue _queue;
    private RankHistoryView _view;
    private StatsPeriod _period;
    private DateOnly? _historyStart;
    private List<RankPointDto> _points;
    private List<RankAxisMarkDto> _axis;

    /// <summary>File tracée.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Granularité de la courbe.</summary>
    public RankHistoryView View
    {
        get { return _view; }
        set { _view = value; }
    }

    /// <summary>Période de la courbe.</summary>
    public StatsPeriod Period
    {
        get { return _period; }
        set { _period = value; }
    }

    /// <summary>Jour du premier relevé de cette file par l'application ; <c>null</c> si aucun.</summary>
    public DateOnly? HistoryStart
    {
        get { return _historyStart; }
        set { _historyStart = value; }
    }

    /// <summary>Points de la courbe, du plus ancien au plus récent ; moins de deux points : pas de courbe.</summary>
    public List<RankPointDto> Points
    {
        get { return _points; }
        set { _points = value; }
    }

    /// <summary>Repères de l'axe vertical, du plus bas au plus haut.</summary>
    public List<RankAxisMarkDto> Axis
    {
        get { return _axis; }
        set { _axis = value; }
    }

    /// <summary>Initialise une courbe vide.</summary>
    public RankHistoryDto()
    {
        _queue = RankedQueue.SoloDuo;
        _view = RankHistoryView.PerGame;
        _period = StatsPeriod.Season;
        _historyStart = null;
        _points = new List<RankPointDto>();
        _axis = new List<RankAxisMarkDto>();
    }
}
