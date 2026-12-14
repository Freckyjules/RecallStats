namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Rangée de runes dans une branche.</summary>
public class DataDragonRuneSlotResponse
{
    private List<DataDragonRuneResponse> _runes;

    /// <summary>Les runes au choix.</summary>
    public List<DataDragonRuneResponse> Runes
    {
        get { return _runes; }
        set { _runes = value; }
    }

    /// <summary>Initialise une rangée vide, pour la désérialisation.</summary>
    public DataDragonRuneSlotResponse()
    {
        _runes = new List<DataDragonRuneResponse>();
    }
}
