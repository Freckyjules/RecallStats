using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Réponse de l'API Summoner-v4 de Riot, réduite à ce que l'application affiche.</summary>
public class RiotSummonerResponse
{
    private int _profileIconId;
    private long _summonerLevel;

    /// <summary>Numéro de l'icône de profil.</summary>
    [JsonPropertyName("profileIconId")]
    public int ProfileIconId
    {
        get { return _profileIconId; }
        set { _profileIconId = value; }
    }

    /// <summary>Niveau du compte ; Riot l'envoie sur un entier long.</summary>
    [JsonPropertyName("summonerLevel")]
    public long SummonerLevel
    {
        get { return _summonerLevel; }
        set { _summonerLevel = value; }
    }

    /// <summary>Initialise une réponse vide, pour la désérialisation.</summary>
    public RiotSummonerResponse()
    {
        _profileIconId = 0;
        _summonerLevel = 0;
    }
}
