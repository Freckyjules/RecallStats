using System.ComponentModel.DataAnnotations;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Demande de la liste des parties.</summary>
public class GameListQueryDto
{
    /// <summary>Nombre de parties montrées à l'ouverture.</summary>
    public const int DefaultCount = 10;

    private const int MaxCount = 1000;

    private MatchQueue? _queue;
    private int _count;
    private string? _championId;
    private string? _opponentId;
    private LaneRole? _role;

    /// <summary>Type de partie ; toutes s'il est absent.</summary>
    public MatchQueue? Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Nombre de parties voulues, à partir de la plus récente.</summary>
    [Range(1, MaxCount)]
    public int Count
    {
        get { return _count; }
        set { _count = value; }
    }

    /// <summary>Mon champion, au format Riot (ex. <c>Ahri</c>) ; avec l'adversaire et le rôle, ne garde que ce matchup.</summary>
    [MaxLength(32)]
    public string? ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Champion adverse de lane, au format Riot (ex. <c>Zed</c>).</summary>
    [MaxLength(32)]
    public string? OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Rôle du matchup.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Indique qu'un matchup complet est demandé : champion, adversaire et rôle.</summary>
    public bool IsMatchup => !string.IsNullOrEmpty(_championId) && !string.IsNullOrEmpty(_opponentId) && _role is not null;

    /// <summary>Initialise une demande des dernières parties, tous types confondus.</summary>
    public GameListQueryDto()
    {
        _queue = null;
        _count = DefaultCount;
        _championId = null;
        _opponentId = null;
        _role = null;
    }
}
