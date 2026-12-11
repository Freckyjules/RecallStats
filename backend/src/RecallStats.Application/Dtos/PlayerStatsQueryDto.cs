using RecallStats.Application.PlayerStats;

namespace RecallStats.Application.Dtos;

/// <summary>Période demandée pour les statistiques du joueur.</summary>
public class PlayerStatsQueryDto
{
    private StatsPeriod _period;
    private DateOnly? _from;
    private DateOnly? _to;

    /// <summary>Période choisie ; la saison en cours par défaut.</summary>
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

    /// <summary>Initialise une demande sur la saison en cours.</summary>
    public PlayerStatsQueryDto()
    {
        _period = StatsPeriod.Season;
        _from = null;
        _to = null;
    }
}
