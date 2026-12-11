namespace RecallStats.Application.Dtos;

/// <summary>Compte trouvé chez Riot, avec la casse officielle de son Riot ID.</summary>
public class RiotAccountDto
{
    private string _puuid;
    private string _gameName;
    private string _tagLine;

    /// <summary>Identifiant Riot permanent du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Nom du Riot ID, avec la casse enregistrée chez Riot.</summary>
    public string GameName
    {
        get { return _gameName; }
        set { _gameName = value; }
    }

    /// <summary>Tag du Riot ID, avec la casse enregistrée chez Riot.</summary>
    public string TagLine
    {
        get { return _tagLine; }
        set { _tagLine = value; }
    }

    /// <summary>Initialise un compte vide.</summary>
    public RiotAccountDto()
    {
        _puuid = string.Empty;
        _gameName = string.Empty;
        _tagLine = string.Empty;
    }
}
