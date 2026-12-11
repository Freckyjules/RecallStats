using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Dernier état connu d'un joueur dans une file classée : rang, LP et bilan de la saison.</summary>
public class RankedQueueStats
{
    private int _id;
    private string _puuid;
    private RankedQueue _queue;
    private bool _isRanked;
    private string _tier;
    private string _division;
    private int _leaguePoints;
    private int _wins;
    private int _losses;
    private DateTimeOffset _updatedAt;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant Riot permanent du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>File concernée.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Indique que le joueur a un classement dans cette file ; sinon il est « Non classé ».</summary>
    public bool IsRanked
    {
        get { return _isRanked; }
        set { _isRanked = value; }
    }

    /// <summary>Palier au format Riot (ex. <c>GOLD</c>), vide si non classé.</summary>
    public string Tier
    {
        get { return _tier; }
        set { _tier = value; }
    }

    /// <summary>Division au format Riot (<c>I</c> à <c>IV</c>), vide si non classé.</summary>
    public string Division
    {
        get { return _division; }
        set { _division = value; }
    }

    /// <summary>Points de ligue dans la division.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Victoires de la saison en cours dans cette file.</summary>
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Défaites de la saison en cours dans cette file.</summary>
    public int Losses
    {
        get { return _losses; }
        set { _losses = value; }
    }

    /// <summary>Moment où ces données ont été lues chez Riot.</summary>
    public DateTimeOffset UpdatedAt
    {
        get { return _updatedAt; }
        set { _updatedAt = value; }
    }

    /// <summary>Initialise un état vide, non classé.</summary>
    public RankedQueueStats()
    {
        _id = 0;
        _puuid = string.Empty;
        _queue = RankedQueue.SoloDuo;
        _isRanked = false;
        _tier = string.Empty;
        _division = string.Empty;
        _leaguePoints = 0;
        _wins = 0;
        _losses = 0;
        _updatedAt = DateTimeOffset.MinValue;
    }
}
