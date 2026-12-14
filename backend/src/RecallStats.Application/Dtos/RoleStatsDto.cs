using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Stats par rôle sur une période, dans l'ordre de la carte.</summary>
public class RoleStatsDto
{
    private MatchQueue? _queue;
    private StatsPeriod _period;
    private List<RoleStatsRowDto> _roles;

    /// <summary>Type de partie compté ; <c>null</c> pour tous.</summary>
    public MatchQueue? Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Période comptée.</summary>
    public StatsPeriod Period
    {
        get { return _period; }
        set { _period = value; }
    }

    /// <summary>Les cinq rôles, de Top à Support, même sans partie.</summary>
    public List<RoleStatsRowDto> Roles
    {
        get { return _roles; }
        set { _roles = value; }
    }

    /// <summary>Initialise des stats vides.</summary>
    public RoleStatsDto()
    {
        _queue = null;
        _period = StatsPeriod.Season;
        _roles = new List<RoleStatsRowDto>();
    }
}
