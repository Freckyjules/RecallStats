namespace RecallStats.Application.Dtos;

/// <summary>Moyenne d'un critère sur les débriefs d'un matchup.</summary>
public class DebriefAverageDto
{
    private string _key;
    private string _label;
    private double? _average;

    /// <summary>Clé du critère.</summary>
    public string Key
    {
        get { return _key; }
        set { _key = value; }
    }

    /// <summary>Nom du critère.</summary>
    public string Label
    {
        get { return _label; }
        set { _label = value; }
    }

    /// <summary>Moyenne des seules notes données ; <c>null</c> si le critère n'a jamais été noté.</summary>
    public double? Average
    {
        get { return _average; }
        set { _average = value; }
    }

    /// <summary>Initialise une moyenne vide.</summary>
    public DebriefAverageDto()
    {
        _key = string.Empty;
        _label = string.Empty;
        _average = null;
    }
}
