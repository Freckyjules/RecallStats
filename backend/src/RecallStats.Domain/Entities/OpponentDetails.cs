namespace RecallStats.Domain.Entities;

/// <summary>Chiffres et objets de l'adversaire de lane dans une partie jouée.</summary>
public class OpponentDetails
{
    private int _kills;
    private int _deaths;
    private int _assists;
    private int _creepScore;
    private List<int> _itemIds;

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

    /// <summary>Objets de l'adversaire en fin de partie, dans l'ordre des emplacements, emplacements vides exclus.</summary>
    public List<int> ItemIds
    {
        get { return _itemIds; }
        set { _itemIds = value; }
    }

    /// <summary>Initialise des chiffres vides.</summary>
    public OpponentDetails()
    {
        _kills = 0;
        _deaths = 0;
        _assists = 0;
        _creepScore = 0;
        _itemIds = new List<int>();
    }
}
