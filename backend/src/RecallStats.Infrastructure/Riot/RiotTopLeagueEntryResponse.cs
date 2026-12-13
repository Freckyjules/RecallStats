using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Joueur d'un palier Master, Grandmaster ou Challenger dans League-v4.</summary>
public class RiotTopLeagueEntryResponse
{
    private string _puuid;
    private int _leaguePoints;

    /// <summary>Identifiant Riot du joueur.</summary>
    [JsonPropertyName("puuid")]
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>LP du joueur.</summary>
    [JsonPropertyName("leaguePoints")]
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Initialise un joueur vide, pour la désérialisation.</summary>
    public RiotTopLeagueEntryResponse()
    {
        _puuid = string.Empty;
        _leaguePoints = 0;
    }
}
