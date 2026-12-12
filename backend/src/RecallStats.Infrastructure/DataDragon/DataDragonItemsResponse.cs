namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Fichier <c>item.json</c> de Data Dragon.</summary>
public class DataDragonItemsResponse
{
    private Dictionary<string, DataDragonItemResponse> _data;

    /// <summary>Les objets, par identifiant.</summary>
    public Dictionary<string, DataDragonItemResponse> Data
    {
        get { return _data; }
        set { _data = value; }
    }

    /// <summary>Initialise une liste vide, pour la désérialisation.</summary>
    public DataDragonItemsResponse()
    {
        _data = new Dictionary<string, DataDragonItemResponse>();
    }
}
