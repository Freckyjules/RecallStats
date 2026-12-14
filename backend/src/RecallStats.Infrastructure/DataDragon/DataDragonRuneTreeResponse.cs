namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Branche de runes dans le fichier <c>runesReforged.json</c> de Data Dragon.</summary>
public class DataDragonRuneTreeResponse
{
    private List<DataDragonRuneSlotResponse> _slots;

    /// <summary>Les rangées de runes, les principales en premier.</summary>
    public List<DataDragonRuneSlotResponse> Slots
    {
        get { return _slots; }
        set { _slots = value; }
    }

    /// <summary>Initialise une branche vide, pour la désérialisation.</summary>
    public DataDragonRuneTreeResponse()
    {
        _slots = new List<DataDragonRuneSlotResponse>();
    }
}
