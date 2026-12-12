using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Courbe demandée : file, granularité et période.</summary>
public class RankHistoryQueryDto
{
    private RankedQueue _queue;
    private RankHistoryView _view;
    private StatsPeriod _period;
    private DateOnly? _from;
    private DateOnly? _to;

    /// <summary>File tracée ; Solo/Duo par défaut.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Granularité ; par partie par défaut.</summary>
    public RankHistoryView View
    {
        get { return _view; }
        set { _view = value; }
    }

    /// <summary>Période ; la saison en cours par défaut.</summary>
    public StatsPeriod Period
    {
        get { return _period; }
        set { _period = value; }
    }

    /// <summary>Premier jour inclus, pour une période entre deux dates.</summary>
    public DateOnly? From
    {
        get { return _from; }
        set { _from = value; }
    }

    /// <summary>Dernier jour inclus, pour une période entre deux dates.</summary>
    public DateOnly? To
    {
        get { return _to; }
        set { _to = value; }
    }

    /// <summary>Initialise la demande par défaut : Solo/Duo, par partie, saison en cours.</summary>
    public RankHistoryQueryDto()
    {
        _queue = RankedQueue.SoloDuo;
        _view = RankHistoryView.PerGame;
        _period = StatsPeriod.Season;
        _from = null;
        _to = null;
    }
}
