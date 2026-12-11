namespace RecallStats.Application.Dtos;

/// <summary>Compte suivi, tel qu'affiché par l'application.</summary>
public class TrackedAccountDto
{
    private string _riotId;
    private string _gameName;
    private string _tagLine;
    private string _region;

    /// <summary>Riot ID complet avec la casse enregistrée chez Riot (ex. <c>Zephyr#EUW</c>).</summary>
    public string RiotId
    {
        get { return _riotId; }
        set { _riotId = value; }
    }

    /// <summary>Nom du Riot ID, partie avant le <c>#</c>.</summary>
    public string GameName
    {
        get { return _gameName; }
        set { _gameName = value; }
    }

    /// <summary>Tag du Riot ID, partie après le <c>#</c>.</summary>
    public string TagLine
    {
        get { return _tagLine; }
        set { _tagLine = value; }
    }

    /// <summary>Code du serveur sur lequel le compte est suivi.</summary>
    public string Region
    {
        get { return _region; }
        set { _region = value; }
    }

    /// <summary>Initialise un compte vide, pour la désérialisation.</summary>
    public TrackedAccountDto()
    {
        _riotId = string.Empty;
        _gameName = string.Empty;
        _tagLine = string.Empty;
        _region = string.Empty;
    }
}
