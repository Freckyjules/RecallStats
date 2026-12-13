using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Palier Master, Grandmaster ou Challenger dans League-v4.</summary>
public class RiotTopLeagueResponse
{
    private List<RiotTopLeagueEntryResponse> _entries;

    /// <summary>Les joueurs du palier.</summary>
    [JsonPropertyName("entries")]
    public List<RiotTopLeagueEntryResponse> Entries
    {
        get { return _entries; }
        set { _entries = value; }
    }

    /// <summary>Initialise un palier vide, pour la désérialisation.</summary>
    public RiotTopLeagueResponse()
    {
        _entries = new List<RiotTopLeagueEntryResponse>();
    }
}
