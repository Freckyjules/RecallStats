namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Rune dans le fichier de Data Dragon.</summary>
public class DataDragonRuneResponse
{
    private int _id;
    private string _name;
    private string _icon;

    /// <summary>Numéro Riot.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Nom en français.</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Chemin de l'icône, commun à toutes les versions.</summary>
    public string Icon
    {
        get { return _icon; }
        set { _icon = value; }
    }

    /// <summary>Initialise une rune vide, pour la désérialisation.</summary>
    public DataDragonRuneResponse()
    {
        _id = 0;
        _name = string.Empty;
        _icon = string.Empty;
    }
}
