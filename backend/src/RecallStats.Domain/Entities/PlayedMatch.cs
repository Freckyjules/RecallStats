using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Partie déjà lue chez Riot, gardée en local pour ne pas la redemander.</summary>
public class PlayedMatch : IItemGame
{
    private int _id;
    private string _matchId;
    private string _puuid;
    private MatchQueue _queue;
    private DateTimeOffset _gameEndAt;
    private bool _win;
    private bool _isRemake;
    private LaneRole? _role;
    private string _championName;
    private string _opponentChampionName;
    private List<int>? _purchasedItems;
    private MatchDetails? _details;
    private bool _isLaneGapRead;
    private int? _creepScoreGapAt15;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant de la partie chez Riot (ex. <c>EUW1_7012345678</c>).</summary>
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

    /// <summary>Type de partie.</summary>
    public MatchQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Fin de la partie, qui la range dans une période.</summary>
    public DateTimeOffset GameEndAt
    {
        get { return _gameEndAt; }
        set { _gameEndAt = value; }
    }

    /// <summary>Indique que le joueur a gagné.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Indique une partie annulée en remake, qui ne compte ni en victoire ni en défaite.</summary>
    public bool IsRemake
    {
        get { return _isRemake; }
        set { _isRemake = value; }
    }

    /// <summary>Rôle réellement joué, après les échanges de rôle ; <c>null</c> si Riot ne l'a pas déterminé.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Champion joué, au format Riot (ex. <c>Ahri</c>).</summary>
    public string ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Champion ennemi qui jouait le même rôle, au format Riot ; vide s'il est inconnu.</summary>
    public string OpponentChampionName
    {
        get { return _opponentChampionName; }
        set { _opponentChampionName = value; }
    }

    /// <summary>Identifiants des objets achetés, dans l'ordre et sans les achats annulés ; <c>null</c> tant que la chronologie de la partie n'est pas lue.</summary>
    public List<int>? PurchasedItems
    {
        get { return _purchasedItems; }
        set { _purchasedItems = value; }
    }

    /// <summary>Détail de la partie ; <c>null</c> pour une partie enregistrée avant qu'il soit gardé.</summary>
    public MatchDetails? Details
    {
        get { return _details; }
        set { _details = value; }
    }

    /// <summary>Le déroulé de la partie a été lu pour l'écart de CS à 15 min, qu'il ait pu être calculé ou non.</summary>
    public bool IsLaneGapRead
    {
        get { return _isLaneGapRead; }
        set { _isLaneGapRead = value; }
    }

    /// <summary>Écart de CS avec l'adversaire de lane à 15 min ; <c>null</c> si la partie s'est arrêtée avant ou sans adversaire connu.</summary>
    public int? CreepScoreGapAt15
    {
        get { return _creepScoreGapAt15; }
        set { _creepScoreGapAt15 = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public PlayedMatch()
    {
        _id = 0;
        _matchId = string.Empty;
        _puuid = string.Empty;
        _queue = MatchQueue.SoloDuo;
        _gameEndAt = DateTimeOffset.MinValue;
        _win = false;
        _isRemake = false;
        _role = null;
        _championName = string.Empty;
        _opponentChampionName = string.Empty;
        _purchasedItems = null;
        _details = null;
        _isLaneGapRead = false;
        _creepScoreGapAt15 = null;
    }
}
