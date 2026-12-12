using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Réponse de l'API Match-v5 pour une partie ; seuls les champs utiles sont lus.</summary>
public class RiotMatchResponse
{
    private RiotMatchInfoResponse _info;

    /// <summary>Déroulé de la partie.</summary>
    [JsonPropertyName("info")]
    public RiotMatchInfoResponse Info
    {
        get { return _info; }
        set { _info = value; }
    }

    /// <summary>Initialise une réponse vide, pour la désérialisation.</summary>
    public RiotMatchResponse()
    {
        _info = new RiotMatchInfoResponse();
    }
}
