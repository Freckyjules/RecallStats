namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Fichier <c>summoner.json</c> de Data Dragon.</summary>
public class DataDragonSpellsResponse
{
    private Dictionary<string, DataDragonSpellResponse> _data;

    /// <summary>Les sorts, par identifiant.</summary>
    public Dictionary<string, DataDragonSpellResponse> Data
    {
        get { return _data; }
        set { _data = value; }
    }

    /// <summary>Initialise une liste vide, pour la désérialisation.</summary>
    public DataDragonSpellsResponse()
    {
        _data = new Dictionary<string, DataDragonSpellResponse>();
    }
}
