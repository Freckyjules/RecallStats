namespace RecallStats.Application.Dtos;

/// <summary>Champion tel qu'affiché par l'application.</summary>
public class ChampionDto
{
    private string _id;
    private string _name;
    private string _imageUrl;

    /// <summary>Identifiant Riot, stable et sans accent (ex. <c>MonkeyKing</c>).</summary>
    public string Id
    {
        get { return _id; }
        set { _id = value; }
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

    /// <summary>Initialise un champion vide.</summary>
    public ChampionDto()
    {
        _id = string.Empty;
        _name = string.Empty;
        _imageUrl = string.Empty;
    }
}
