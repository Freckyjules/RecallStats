namespace RecallStats.Application.Dtos;

/// <summary>Objet joué à une position du build, avec sa fréquence et son résultat.</summary>
public class ItemPickDto
{
    private ItemDto _item;
    private int _games;
    private double _pickRate;
    private double _winRate;

    /// <summary>L'objet.</summary>
    public ItemDto Item
    {
        get { return _item; }
        set { _item = value; }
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

    /// <summary>Initialise un choix vide.</summary>
    public ItemPickDto()
    {
        _item = new ItemDto();
        _games = 0;
        _pickRate = 0;
        _winRate = 0;
    }
}
