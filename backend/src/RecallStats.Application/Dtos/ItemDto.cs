namespace RecallStats.Application.Dtos;

/// <summary>Objet affiché : nom français et icône.</summary>
public class ItemDto
{
    private int _id;
    private string _name;
    private string _imageUrl;

    /// <summary>Identifiant Riot.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Nom français.</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Adresse de l'icône, vide si elle est indisponible.</summary>
    public string ImageUrl
    {
        get { return _imageUrl; }
        set { _imageUrl = value; }
    }

    /// <summary>Initialise un objet vide.</summary>
    public ItemDto()
    {
        _id = 0;
        _name = string.Empty;
        _imageUrl = string.Empty;
    }
}
