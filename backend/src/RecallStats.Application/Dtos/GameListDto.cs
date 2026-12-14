namespace RecallStats.Application.Dtos;

/// <summary>Dernières parties du joueur.</summary>
public class GameListDto
{
    private List<GameDto> _games;
    private bool _hasMore;
    private bool _hasMissingDetails;

    /// <summary>Les parties, de la plus récente à la plus ancienne.</summary>
    public List<GameDto> Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Indique que des parties plus anciennes existent.</summary>
    public bool HasMore
    {
        get { return _hasMore; }
        set { _hasMore = value; }
    }

    /// <summary>Indique que le détail d'au moins une partie n'a pas pu être lu chez Riot.</summary>
    public bool HasMissingDetails
    {
        get { return _hasMissingDetails; }
        set { _hasMissingDetails = value; }
    }

    /// <summary>Initialise une liste vide.</summary>
    public GameListDto()
    {
        _games = new List<GameDto>();
        _hasMore = false;
        _hasMissingDetails = false;
    }
}
