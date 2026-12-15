namespace RecallStats.Domain.Entities;

/// <summary>Joueur classé Diamant I ou plus en Solo/Duo, dont on cherche les champions de prédilection.</summary>
public class TopPlayer
{
    private int _id;
    private string _puuid;
    private string _region;
    private int _leaguePoints;
    private DateTimeOffset _listedAt;
    private DateTimeOffset? _surveyedAt;
    private List<int> _specialtyKeys;
    private bool _isMaster;
    private DateTimeOffset? _matchesReadAt;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant Riot du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Code de son serveur (ex. <c>KR</c>).</summary>
    public string Region
    {
        get { return _region; }
        set { _region = value; }
    }

    /// <summary>LP à la dernière lecture du classement.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Dernière fois que le joueur a été vu dans le classement.</summary>
    public DateTimeOffset ListedAt
    {
        get { return _listedAt; }
        set { _listedAt = value; }
    }

    /// <summary>Dernière lecture de ses champions ; <c>null</c> si elle n'a jamais été faite.</summary>
    public DateTimeOffset? SurveyedAt
    {
        get { return _surveyedAt; }
        set { _surveyedAt = value; }
    }

    /// <summary>Numéros Riot de ses champions les plus joués, du plus joué au moins joué, sans ceux délaissés depuis longtemps.</summary>
    public List<int> SpecialtyKeys
    {
        get { return _specialtyKeys; }
        set { _specialtyKeys = value; }
    }

    /// <summary>Indique que le joueur est Master, Grand Maître ou Challenger, et pas seulement Diamant I.</summary>
    public bool IsMaster
    {
        get { return _isMaster; }
        set { _isMaster = value; }
    }

    /// <summary>Dernière fois que toutes ses parties ont été lues pour « Master + » ; <c>null</c> si elles ne l'ont jamais été.</summary>
    public DateTimeOffset? MatchesReadAt
    {
        get { return _matchesReadAt; }
        set { _matchesReadAt = value; }
    }

    /// <summary>Initialise un joueur vide, sans champion connu.</summary>
    public TopPlayer()
    {
        _id = 0;
        _puuid = string.Empty;
        _region = string.Empty;
        _leaguePoints = 0;
        _listedAt = DateTimeOffset.MinValue;
        _surveyedAt = null;
        _specialtyKeys = new List<int>();
        _isMaster = false;
        _matchesReadAt = null;
    }
}
