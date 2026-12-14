using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Rune choisie par un joueur.</summary>
public class RiotMatchPerkSelectionResponse
{
    private int _perk;

    /// <summary>Numéro Riot de la rune.</summary>
    [JsonPropertyName("perk")]
    public int Perk
    {
        get { return _perk; }
        set { _perk = value; }
    }

    /// <summary>Initialise une rune vide, pour la désérialisation.</summary>
    public RiotMatchPerkSelectionResponse()
    {
        _perk = 0;
    }
}
