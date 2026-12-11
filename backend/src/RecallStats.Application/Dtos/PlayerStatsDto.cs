using RecallStats.Application.PlayerStats;

namespace RecallStats.Application.Dtos;

/// <summary>Statistiques du compte suivi : une entrée par file classée, Solo/Duo en premier.</summary>
public class PlayerStatsDto
{
    private StatsPeriod _period;
    private DateOnly? _from;
    private DateOnly? _to;
    private DateTimeOffset _updatedAt;
    private bool _refreshFailed;
    private List<QueueStatsDto> _queues;

    /// <summary>Période sur laquelle sont comptées les victoires et les défaites.</summary>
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

    /// <summary>Dernière lecture réussie chez Riot.</summary>
    public DateTimeOffset UpdatedAt
    {
        get { return _updatedAt; }
        set { _updatedAt = value; }
    }

    /// <summary>Indique que Riot n'a pas répondu : les statistiques sont les dernières connues.</summary>
    public bool RefreshFailed
    {
        get { return _refreshFailed; }
        set { _refreshFailed = value; }
    }

    /// <summary>Statistiques par file, Solo/Duo puis Flex.</summary>
    public List<QueueStatsDto> Queues
    {
        get { return _queues; }
        set { _queues = value; }
    }

    /// <summary>Initialise des statistiques vides.</summary>
    public PlayerStatsDto()
    {
        _period = StatsPeriod.Season;
        _from = null;
        _to = null;
        _updatedAt = DateTimeOffset.MinValue;
        _refreshFailed = false;
        _queues = new List<QueueStatsDto>();
    }
}
