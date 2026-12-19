using System.ComponentModel.DataAnnotations;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Un rang daté, lu hors de l'application.</summary>
public class ImportedRankDto
{
    private RankedQueue _queue;
    private string _tier;
    private string _division;
    private int _leaguePoints;
    private DateTimeOffset _recordedAt;

    /// <summary>File concernée.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Palier au format Riot (ex. <c>GOLD</c>).</summary>
    [Required]
    [MaxLength(16)]
    public string Tier
    {
        get { return _tier; }
        set { _tier = value; }
    }

    /// <summary>Division au format Riot (ex. <c>II</c>).</summary>
    [Required]
    [MaxLength(4)]
    public string Division
    {
        get { return _division; }
        set { _division = value; }
    }

    /// <summary>Points de ligue.</summary>
    [Range(0, 10000)]
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Moment du rang.</summary>
    public DateTimeOffset RecordedAt
    {
        get { return _recordedAt; }
        set { _recordedAt = value; }
    }

    /// <summary>Initialise un rang vide, pour la désérialisation.</summary>
    public ImportedRankDto()
    {
        _queue = RankedQueue.SoloDuo;
        _tier = string.Empty;
        _division = string.Empty;
        _leaguePoints = 0;
        _recordedAt = DateTimeOffset.MinValue;
    }
}
