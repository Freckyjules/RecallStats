namespace RecallStats.Application.Dtos;

/// <summary>Serveur proposé au joueur lors de la déclaration de son compte.</summary>
public class RegionDto
{
    private string _code;
    private string _name;
    private bool _isDefault;

    /// <summary>Code court du serveur, tel qu'affiché dans le jeu (ex. <c>EUW</c>).</summary>
    public string Code
    {
        get { return _code; }
        set { _code = value; }
    }

    /// <summary>Nom lisible du serveur (ex. « Europe Ouest »).</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    /// <summary>Indique le serveur présélectionné quand aucun compte n'est suivi.</summary>
    public bool IsDefault
    {
        get { return _isDefault; }
        set { _isDefault = value; }
    }

    /// <summary>Initialise un serveur vide, pour la désérialisation.</summary>
    public RegionDto()
    {
        _code = string.Empty;
        _name = string.Empty;
        _isDefault = false;
    }

    /// <summary>Initialise un serveur avec ses valeurs.</summary>
    /// <param name="code">Code court du serveur.</param>
    /// <param name="name">Nom lisible du serveur.</param>
    /// <param name="isDefault">Indique le serveur présélectionné.</param>
    public RegionDto(string code, string name, bool isDefault)
    {
        _code = code;
        _name = name;
        _isDefault = isDefault;
    }
}
