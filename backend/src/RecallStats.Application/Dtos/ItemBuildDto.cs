namespace RecallStats.Application.Dtos;

/// <summary>Enchaînement des trois premiers objets, avec sa fréquence et son résultat.</summary>
public class ItemBuildDto
{
    private List<ItemDto> _items;
    private int _games;
    private double _pickRate;
    private double _winRate;
    private bool _isReliable;

    /// <summary>Les trois objets, dans l'ordre d'achat.</summary>
    public List<ItemDto> Items
    {
        get { return _items; }
        set { _items = value; }
    }

    /// <summary>Nombre de parties concernées.</summary>
    public int Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Part des parties, en pourcentage avec une décimale.</summary>
    public double PickRate
    {
        get { return _pickRate; }
        set { _pickRate = value; }
    }

    /// <summary>Victoires dans ces parties, en pourcentage avec une décimale.</summary>
    public double WinRate
    {
        get { return _winRate; }
        set { _winRate = value; }
    }

    /// <summary>Indique qu'il y a assez de parties pour se fier au pourcentage de victoires.</summary>
    public bool IsReliable
    {
        get { return _isReliable; }
        set { _isReliable = value; }
    }

    /// <summary>Initialise un enchaînement vide.</summary>
    public ItemBuildDto()
    {
        _items = new List<ItemDto>();
        _games = 0;
        _pickRate = 0;
        _winRate = 0;
        _isReliable = false;
    }
}
