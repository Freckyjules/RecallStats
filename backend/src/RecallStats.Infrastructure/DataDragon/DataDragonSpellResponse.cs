namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Sort d'invocateur dans le fichier de Data Dragon.</summary>
public class DataDragonSpellResponse
{
    private string _id;
    private string _key;
    private string _name;

    /// <summary>Identifiant (ex. <c>SummonerFlash</c>).</summary>
    public string Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Numéro Riot, écrit en texte (ex. <c>4</c>).</summary>
    public string Key
    {
        get { return _key; }
        set { _key = value; }
    }

    /// <summary>Nom en français.</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Initialise un sort vide, pour la désérialisation.</summary>
    public DataDragonSpellResponse()
    {
        _id = string.Empty;
        _key = string.Empty;
        _name = string.Empty;
    }
}
