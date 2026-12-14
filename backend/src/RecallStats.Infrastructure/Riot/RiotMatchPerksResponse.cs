using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Runes d'un joueur dans une partie Match-v5.</summary>
public class RiotMatchPerksResponse
{
    private List<RiotMatchPerkStyleResponse> _styles;

    /// <summary>Les deux branches, la principale en premier.</summary>
    [JsonPropertyName("styles")]
    public List<RiotMatchPerkStyleResponse> Styles
    {
        get { return _styles; }
        set { _styles = value; }
    }

    /// <summary>Initialise des runes vides, pour la désérialisation.</summary>
    public RiotMatchPerksResponse()
    {
        _styles = new List<RiotMatchPerkStyleResponse>();
    }
}
