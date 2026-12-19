namespace RecallStats.Application.Dtos;

/// <summary>Bilan d'un import d'historique.</summary>
public class RankImportResultDto
{
    private int _added;
    private int _ignored;

    /// <summary>Relevés importés, à la place de ceux d'un import précédent.</summary>
    public int Added
    {
        get { return _added; }
        set { _added = value; }
    }

    /// <summary>Relevés laissés de côté : doublons, aberrants, postérieurs au début des relevés de l'application ou dans le futur.</summary>
    public int Ignored
    {
        get { return _ignored; }
        set { _ignored = value; }
    }

    /// <summary>Initialise un bilan vide.</summary>
    public RankImportResultDto()
    {
        _added = 0;
        _ignored = 0;
    }
}
