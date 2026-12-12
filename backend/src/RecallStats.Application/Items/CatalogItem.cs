namespace RecallStats.Application.Items;

/// <summary>Objet du jeu, tel que décrit par Data Dragon.</summary>
public class CatalogItem
{
    private int _id;
    private string _name;
    private string _imageUrl;
    private ItemCategory _category;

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

    /// <summary>Adresse de l'icône, vide si elle est inconnue.</summary>
    public string ImageUrl
    {
        get { return _imageUrl; }
        set { _imageUrl = value; }
    }

    /// <summary>Place de l'objet dans un build.</summary>
    public ItemCategory Category
    {
        get { return _category; }
        set { _category = value; }
    }

    /// <summary>Initialise un objet vide.</summary>
    public CatalogItem()
    {
        _id = 0;
        _name = string.Empty;
        _imageUrl = string.Empty;
        _category = ItemCategory.Other;
    }
}
