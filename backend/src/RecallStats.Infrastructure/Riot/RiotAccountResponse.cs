using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Réponse de l'API Account-v1 de Riot.</summary>
public class RiotAccountResponse
{
    private string _puuid;
    private string? _gameName;
    private string? _tagLine;

    /// <summary>Identifiant Riot permanent du joueur.</summary>
    [JsonPropertyName("puuid")]
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Nom du Riot ID ; Riot peut l'omettre pour un compte sans Riot ID.</summary>
    [JsonPropertyName("gameName")]
    public string? GameName
    {
        get { return _gameName; }
        set { _gameName = value; }
    }

    /// <summary>Tag du Riot ID ; Riot peut l'omettre pour un compte sans Riot ID.</summary>
    [JsonPropertyName("tagLine")]
    public string? TagLine
    {
        get { return _tagLine; }
        set { _tagLine = value; }
    }

    /// <summary>Initialise une réponse vide, pour la désérialisation.</summary>
    public RiotAccountResponse()
    {
        _puuid = string.Empty;
        _gameName = null;
        _tagLine = null;
    }
}
