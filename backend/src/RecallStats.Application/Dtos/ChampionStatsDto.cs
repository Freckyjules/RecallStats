using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Stats par champion sur une période, du plus joué au moins joué.</summary>
public class ChampionStatsDto
{
    private MatchQueue? _queue;
    private StatsPeriod _period;
    private List<ChampionStatsRowDto> _champions;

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

    /// <summary>Les champions joués sur la période, du plus joué au moins joué.</summary>
    public List<ChampionStatsRowDto> Champions
    {
        get { return _champions; }
        set { _champions = value; }
    }

    /// <summary>Initialise des stats vides.</summary>
    public ChampionStatsDto()
    {
        _queue = null;
        _period = StatsPeriod.Season;
        _champions = new List<ChampionStatsRowDto>();
    }
}
