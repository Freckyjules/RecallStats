namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Prix d'un objet.</summary>
public class DataDragonItemGoldResponse
{
    private int _total;
    private bool _purchasable;

    /// <summary>Prix total, composants compris.</summary>
    public int Total
    {
        get { return _total; }
        set { _total = value; }
    }

    /// <summary>L'objet s'achète en boutique.</summary>
    public bool Purchasable
    {
        get { return _purchasable; }
        set { _purchasable = value; }
    }

    /// <summary>Initialise un prix nul, pour la désérialisation.</summary>
    public DataDragonItemGoldResponse()
    {
        _total = 0;
        _purchasable = false;
    }
}
