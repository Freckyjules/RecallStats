using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Branche de runes d'un joueur.</summary>
public class RiotMatchPerkStyleResponse
{
    private List<RiotMatchPerkSelectionResponse> _selections;

    /// <summary>Runes choisies dans la branche, la principale en premier.</summary>
    [JsonPropertyName("selections")]
    public List<RiotMatchPerkSelectionResponse> Selections
    {
        get { return _selections; }
        set { _selections = value; }
    }

    /// <summary>Initialise une branche vide, pour la désérialisation.</summary>
    public RiotMatchPerkStyleResponse()
    {
        _selections = new List<RiotMatchPerkSelectionResponse>();
    }
}
