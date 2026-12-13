using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Maîtrise d'un champion dans Champion-mastery-v4.</summary>
public class RiotChampionMasteryResponse
{
    private int _championId;
    private long _lastPlayTime;

    /// <summary>Numéro Riot du champion.</summary>
    [JsonPropertyName("championId")]
    public int ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Dernière partie avec ce champion, en millisecondes depuis 1970.</summary>
    [JsonPropertyName("lastPlayTime")]
    public long LastPlayTime
    {
        get { return _lastPlayTime; }
        set { _lastPlayTime = value; }
    }

    /// <summary>Initialise une maîtrise vide, pour la désérialisation.</summary>
    public RiotChampionMasteryResponse()
    {
        _championId = 0;
        _lastPlayTime = 0;
    }
}
