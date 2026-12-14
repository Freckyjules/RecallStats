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

    /// <summary>Initialise une demande des dernières parties, tous types confondus.</summary>
    public GameListQueryDto()
    {
        _queue = null;
        _count = DefaultCount;
    }
}
