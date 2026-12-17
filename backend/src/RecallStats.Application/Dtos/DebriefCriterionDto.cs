namespace RecallStats.Application.Dtos;

/// <summary>Critère de l'évaluation, dans l'ordre de l'écran.</summary>
public class DebriefCriterionDto
{
    private string _key;
    private string _group;
    private string _label;
    private string? _hint;
    private int? _suggestion;
    private string? _reason;

    /// <summary>Clé stable du critère, celle de <see cref="DebriefRatingsDto"/> (ex. <c>earlyLane</c>).</summary>
    public string Key
    {
        get { return _key; }
        set { _key = value; }
    }

    /// <summary>Groupe affiché au-dessus (ex. « Phase de lane »).</summary>
    public string Group
    {
        get { return _group; }
        set { _group = value; }
    }

    /// <summary>Nom du critère (ex. « Début de lane »).</summary>
    public string Label
    {
        get { return _label; }
        set { _label = value; }
    }

    /// <summary>Précision sous le nom (ex. « Niveaux 1 à 3 ») ; <c>null</c> s'il n'y en a pas.</summary>
    public string? Hint
    {
        get { return _hint; }
        set { _hint = value; }
    }

    /// <summary>Note proposée d'après le déroulé de la partie ; <c>null</c> sans proposition.</summary>
    public int? Suggestion
    {
        get { return _suggestion; }
        set { _suggestion = value; }
    }

    /// <summary>Ce qui justifie la proposition, ou pourquoi il n'y en a pas ; <c>null</c> sans rien à dire.</summary>
    public string? Reason
    {
        get { return _reason; }
        set { _reason = value; }
    }

    /// <summary>Initialise un critère vide.</summary>
    public DebriefCriterionDto()
    {
        _key = string.Empty;
        _group = string.Empty;
        _label = string.Empty;
        _hint = null;
        _suggestion = null;
        _reason = null;
    }
}
