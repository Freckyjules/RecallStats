using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Stats par champion demandées : type de partie et période.</summary>
public class ChampionStatsQueryDto
{
    private MatchQueue? _queue;
    private StatsPeriod _period;
    private DateOnly? _from;
    private DateOnly? _to;

    /// <summary>Type de partie ; tous s'il est absent.</summary>
    public MatchQueue? Queue
    {
        get { return _queue; }
        set { _queue = value; }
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

    /// <summary>Initialise une demande sur la saison en cours, tous types de partie confondus.</summary>
    public ChampionStatsQueryDto()
    {
        _queue = null;
        _period = StatsPeriod.Season;
        _from = null;
        _to = null;
    }
}
