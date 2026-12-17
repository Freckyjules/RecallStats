namespace RecallStats.Application.Dtos;

/// <summary>Objets les plus joués sur un matchup.</summary>
public class MatchupItemsDto
{
    private int _games;
    private List<ItemBuildDto> _builds;
    private List<ItemPickDto> _fourth;
    private List<ItemPickDto> _fifth;
    private List<ItemPickDto> _boots;
    private List<ItemPickDto> _starters;

    /// <summary>Nombre de parties du matchup dont les objets sont connus.</summary>
    public int Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Les trois enchaînements de trois premiers objets les plus joués.</summary>
    public List<ItemBuildDto> Builds
    {
        get { return _builds; }
        set { _builds = value; }
    }

    /// <summary>Les trois quatrièmes objets les plus joués.</summary>
    public List<ItemPickDto> Fourth
    {
        get { return _fourth; }
        set { _fourth = value; }
    }

    /// <summary>Les trois cinquièmes objets les plus joués.</summary>
    public List<ItemPickDto> Fifth
    {
        get { return _fifth; }
        set { _fifth = value; }
    }

    /// <summary>Les trois paires de chaussures les plus jouées.</summary>
    public List<ItemPickDto> Boots
    {
        get { return _boots; }
        set { _boots = value; }
    }

    /// <summary>Objets de départ les plus joués : le premier achat de la partie, hors potions et balises.</summary>
    public List<ItemPickDto> Starters
    {
        get { return _starters; }
        set { _starters = value; }
    }

    /// <summary>Initialise un matchup sans objet connu.</summary>
    public MatchupItemsDto()
    {
        _games = 0;
        _builds = new List<ItemBuildDto>();
        _fourth = new List<ItemPickDto>();
        _fifth = new List<ItemPickDto>();
        _boots = new List<ItemPickDto>();
        _starters = new List<ItemPickDto>();
    }
}
