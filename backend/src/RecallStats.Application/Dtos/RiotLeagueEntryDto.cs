using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Classement d'un joueur dans une file, lu chez Riot.</summary>
public class RiotLeagueEntryDto
{
    private RankedQueue _queue;
    private string _tier;
    private string _division;
    private int _leaguePoints;
    private int _wins;
    private int _losses;

    /// <summary>File du classement.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Palier au format Riot (ex. <c>GOLD</c>).</summary>
    public string Tier
    {
        get { return _tier; }
        set { _tier = value; }
    }

    /// <summary>Division au format Riot (ex. <c>II</c>).</summary>
    public string Division
    {
        get { return _division; }
        set { _division = value; }
    }

    /// <summary>Points de ligue.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Victoires de la saison.</summary>
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Défaites de la saison.</summary>
    public int Losses
    {
        get { return _losses; }
        set { _losses = value; }
    }

    /// <summary>Initialise un classement vide.</summary>
    public RiotLeagueEntryDto()
    {
        _queue = RankedQueue.SoloDuo;
        _tier = string.Empty;
        _division = string.Empty;
        _leaguePoints = 0;
        _wins = 0;
        _losses = 0;
    }
}
