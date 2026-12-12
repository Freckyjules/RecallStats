namespace RecallStats.Domain.Entities;

/// <summary>Compte League of Legends suivi par l'application : celui dont on affiche les statistiques.</summary>
public class TrackedAccount
{
    private int _id;
    private string _puuid;
    private string _gameName;
    private string _tagLine;
    private string _region;
    private DateTimeOffset _trackedAt;
    private bool _isCurrent;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant Riot permanent du joueur, qui ne change pas quand il change de Riot ID.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Nom du Riot ID, avec la casse enregistrée chez Riot (partie avant le <c>#</c>).</summary>
    public string GameName
    {
        get { return _gameName; }
        set { _gameName = value; }
    }

    /// <summary>Tag du Riot ID, avec la casse enregistrée chez Riot (partie après le <c>#</c>).</summary>
    public string TagLine
    {
        get { return _tagLine; }
        set { _tagLine = value; }
    }

    /// <summary>Code du serveur sur lequel le compte est suivi (ex. <c>EUW</c>).</summary>
    public string Region
    {
        get { return _region; }
        set { _region = value; }
    }

    /// <summary>Moment où le compte a été déclaré.</summary>
    public DateTimeOffset TrackedAt
    {
        get { return _trackedAt; }
        set { _trackedAt = value; }
    }

    /// <summary>Indique le compte affiché ; les autres joueurs suivis sont seulement relevés.</summary>
    public bool IsCurrent
    {
        get { return _isCurrent; }
        set { _isCurrent = value; }
    }

    /// <summary>Riot ID complet, au format <c>Nom#TAG</c>.</summary>
    public string RiotId => $"{_gameName}#{_tagLine}";

    /// <summary>Initialise un compte vide.</summary>
    public TrackedAccount()
    {
        _id = 0;
        _puuid = string.Empty;
        _gameName = string.Empty;
        _tagLine = string.Empty;
        _region = string.Empty;
        _trackedAt = DateTimeOffset.MinValue;
        _isCurrent = false;
    }
}
