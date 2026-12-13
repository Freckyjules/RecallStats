namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Champion dans le fichier de Data Dragon.</summary>
public class DataDragonChampionResponse
{
    private string _id;
    private string _key;
    private string _name;

    /// <summary>Identifiant (ex. <c>MonkeyKing</c>).</summary>
    public string Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Numéro Riot, écrit en texte (ex. <c>62</c>).</summary>
    public string Key
    {
        get { return _key; }
        set { _key = value; }
    }

    /// <summary>Nom en français (ex. « Wukong »).</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Initialise un champion vide, pour la désérialisation.</summary>
    public DataDragonChampionResponse()
    {
        _id = string.Empty;
        _key = string.Empty;
        _name = string.Empty;
    }
}
