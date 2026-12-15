using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Partie Solo/Duo d'un des meilleurs joueurs, gardée pour ne pas la redemander à Riot.</summary>
public class TopPlayerMatch : IItemGame
{
    private int _id;
    private string _matchId;
    private string _puuid;
    private string _region;
    private string _patch;
    private bool _win;
    private bool _isRemake;
    private LaneRole? _role;
    private string _championName;
    private string _opponentChampionName;
    private List<int>? _purchasedItems;
    private bool _isSpecialistGame;
    private bool _isMasterGame;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant de la partie chez Riot.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Joueur dont la partie est enregistrée.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Code du serveur de la partie.</summary>
    public string Region
    {
        get { return _region; }
        set { _region = value; }
    }

    /// <summary>Patch de la partie (ex. <c>16.24</c>).</summary>
    public string Patch
    {
        get { return _patch; }
        set { _patch = value; }
    }

    /// <summary>Indique que le joueur a gagné.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Indique une partie annulée en remake, qui ne compte pas.</summary>
    public bool IsRemake
    {
        get { return _isRemake; }
        set { _isRemake = value; }
    }

    /// <summary>Rôle réellement joué ; <c>null</c> si Riot ne l'a pas déterminé.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Champion joué, au format Riot.</summary>
    public string ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Champion ennemi du même rôle, au format Riot ; vide s'il est inconnu.</summary>
    public string OpponentChampionName
    {
        get { return _opponentChampionName; }
        set { _opponentChampionName = value; }
    }

    /// <summary>Objets achetés, dans l'ordre et sans les achats annulés ; <c>null</c> tant que la chronologie n'est pas lue.</summary>
    public List<int>? PurchasedItems
    {
        get { return _purchasedItems; }
        set { _purchasedItems = value; }
    }

    /// <summary>Indique que la partie a été lue dans la liste d'un spécialiste : elle compte pour « Spécialistes ».</summary>
    public bool IsSpecialistGame
    {
        get { return _isSpecialistGame; }
        set { _isSpecialistGame = value; }
    }

    /// <summary>Indique que le joueur était Master ou plus quand la partie a été lue : elle compte pour « Master + ».</summary>
    public bool IsMasterGame
    {
        get { return _isMasterGame; }
        set { _isMasterGame = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public TopPlayerMatch()
    {
        _id = 0;
        _matchId = string.Empty;
        _puuid = string.Empty;
        _region = string.Empty;
        _patch = string.Empty;
        _win = false;
        _isRemake = false;
        _role = null;
        _championName = string.Empty;
        _opponentChampionName = string.Empty;
        _purchasedItems = null;
        _isSpecialistGame = false;
        _isMasterGame = false;
    }
}
