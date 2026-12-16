namespace RecallStats.Application.Dtos;

/// <summary>Chiffres et objets de l'adversaire de lane, à mettre face aux miens.</summary>
public class GameOpponentDto
{
    private int _kills;
    private int _deaths;
    private int _assists;
    private int _creepScore;
    private List<ItemDto> _items;

    /// <summary>Champions tués par l'adversaire.</summary>
    public int Kills
    {
        get { return _kills; }
        set { _kills = value; }
    }

    /// <summary>Morts de l'adversaire.</summary>
    public int Deaths
    {
        get { return _deaths; }
        set { _deaths = value; }
    }

    /// <summary>Participations de l'adversaire.</summary>
    public int Assists
    {
        get { return _assists; }
        set { _assists = value; }
    }

    /// <summary>Sbires et monstres tués par l'adversaire.</summary>
    public int CreepScore
    {
        get { return _creepScore; }
        set { _creepScore = value; }
    }

    /// <summary>Objets portés en fin de partie, la relique en dernier.</summary>
    public List<ItemDto> Items
    {
        get { return _items; }
        set { _items = value; }
    }

    /// <summary>Initialise des chiffres vides.</summary>
    public GameOpponentDto()
    {
        _kills = 0;
        _deaths = 0;
        _assists = 0;
        _creepScore = 0;
        _items = new List<ItemDto>();
    }
}
