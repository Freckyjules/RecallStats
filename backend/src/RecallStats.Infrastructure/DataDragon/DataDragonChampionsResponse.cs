namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Fichier des champions de Data Dragon ; seuls les champs utiles sont lus.</summary>
public class DataDragonChampionsResponse
{
    private Dictionary<string, DataDragonChampionResponse> _data;

    /// <summary>Champions par identifiant.</summary>
    public Dictionary<string, DataDragonChampionResponse> Data
    {
        get { return _data; }
        set { _data = value; }
    }

    /// <summary>Initialise une liste vide, pour la désérialisation.</summary>
    public DataDragonChampionsResponse()
    {
        _data = new Dictionary<string, DataDragonChampionResponse>();
    }
}
