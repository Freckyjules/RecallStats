namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Objet dans un fichier <c>item.json</c>.</summary>
public class DataDragonItemResponse
{
    private string _name;
    private List<string> _from;
    private List<string> _into;
    private List<string> _tags;
    private DataDragonItemGoldResponse _gold;

    /// <summary>Nom français.</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Identifiants des composants.</summary>
    public List<string> From
    {
        get { return _from; }
        set { _from = value; }
    }

    /// <summary>Identifiants des objets fabriqués à partir de celui-ci.</summary>
    public List<string> Into
    {
        get { return _into; }
        set { _into = value; }
    }

    /// <summary>Étiquettes (ex. <c>Boots</c>, <c>Consumable</c>).</summary>
    public List<string> Tags
    {
        get { return _tags; }
        set { _tags = value; }
    }

    /// <summary>Prix.</summary>
    public DataDragonItemGoldResponse Gold
    {
        get { return _gold; }
        set { _gold = value; }
    }

    /// <summary>Initialise un objet vide, pour la désérialisation.</summary>
    public DataDragonItemResponse()
    {
        _name = string.Empty;
        _from = new List<string>();
        _into = new List<string>();
        _tags = new List<string>();
        _gold = new DataDragonItemGoldResponse();
    }
}
