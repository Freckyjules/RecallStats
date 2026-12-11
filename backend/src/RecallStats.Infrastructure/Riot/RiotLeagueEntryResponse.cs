using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Entrée de l'API League-v4 : le classement d'un joueur dans une file.</summary>
public class RiotLeagueEntryResponse
{
    private string _queueType;
    private string _tier;
    private string _rank;
    private int _leaguePoints;
    private int _wins;
    private int _losses;

    /// <summary>Type de file (ex. <c>RANKED_SOLO_5x5</c>).</summary>
    [JsonPropertyName("queueType")]
    public string QueueType
    {
        get { return _queueType; }
        set { _queueType = value; }
    }

    /// <summary>Palier (ex. <c>GOLD</c>).</summary>
    [JsonPropertyName("tier")]
    public string Tier
    {
        get { return _tier; }
        set { _tier = value; }
    }

    /// <summary>Division (ex. <c>II</c>).</summary>
    [JsonPropertyName("rank")]
    public string Rank
    {
        get { return _rank; }
        set { _rank = value; }
    }

    /// <summary>Points de ligue.</summary>
    [JsonPropertyName("leaguePoints")]
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Victoires de la saison.</summary>
    [JsonPropertyName("wins")]
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Défaites de la saison.</summary>
    [JsonPropertyName("losses")]
    public int Losses
    {
        get { return _losses; }
        set { _losses = value; }
    }

    /// <summary>Initialise une entrée vide, pour la désérialisation.</summary>
    public RiotLeagueEntryResponse()
    {
        _queueType = string.Empty;
        _tier = string.Empty;
        _rank = string.Empty;
        _leaguePoints = 0;
        _wins = 0;
        _losses = 0;
    }
}
