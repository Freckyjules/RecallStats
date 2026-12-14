namespace RecallStats.Application.Dtos;

/// <summary>Élément du jeu montré par son icône : rune ou sort d'invocateur.</summary>
public class IconDto
{
    private string _name;
    private string _imageUrl;

    /// <summary>Nom français.</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Adresse de l'icône ; vide si elle est indisponible.</summary>
    public string ImageUrl
    {
        get { return _imageUrl; }
        set { _imageUrl = value; }
    }

    /// <summary>Initialise un élément sans nom ni icône.</summary>
    public IconDto()
    {
        _name = string.Empty;
        _imageUrl = string.Empty;
    }
}
