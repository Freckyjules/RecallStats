namespace RecallStats.Application.Dtos;

/// <summary>Champion tel qu'affiché par l'application.</summary>
public class ChampionDto
{
    private string _id;
    private int _key;
    private string _name;
    private string _imageUrl;
    private string _splashUrl;

    /// <summary>Identifiant Riot, stable et sans accent (ex. <c>MonkeyKing</c>).</summary>
    public string Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Numéro Riot, utilisé par certaines API à la place de l'identifiant ; 0 s'il est inconnu.</summary>
    public int Key
    {
        get { return _key; }
        set { _key = value; }
    }

    /// <summary>Nom affiché en français (ex. « Wukong »).</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Adresse du portrait chez Data Dragon ; vide s'il est indisponible.</summary>
    public string ImageUrl
    {
        get { return _imageUrl; }
        set { _imageUrl = value; }
    }

    /// <summary>Adresse de la grande illustration du champion chez Data Dragon ; vide si elle est indisponible.</summary>
    public string SplashUrl
    {
        get { return _splashUrl; }
        set { _splashUrl = value; }
    }

    /// <summary>Initialise un champion vide.</summary>
    public ChampionDto()
    {
        _id = string.Empty;
        _key = 0;
        _name = string.Empty;
        _imageUrl = string.Empty;
        _splashUrl = string.Empty;
    }
}
