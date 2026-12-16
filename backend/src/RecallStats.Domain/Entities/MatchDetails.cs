namespace RecallStats.Domain.Entities;

/// <summary>Détail d'une partie jouée : mes chiffres, mon équipement, les dix champions et les chiffres de mon adversaire de lane.</summary>
public class MatchDetails
{
    private int _kills;
    private int _deaths;
    private int _assists;
    private int _creepScore;
    private int _killParticipation;
    private int _durationSeconds;
    private List<int> _itemIds;
    private int _keystoneId;
    private List<int> _summonerSpellIds;
    private List<string> _blueTeam;
    private List<string> _redTeam;
    private OpponentDetails? _opponent;

    /// <summary>Champions ennemis tués.</summary>
    public int Kills
    {
        get { return _kills; }
        set { _kills = value; }
    }

    /// <summary>Morts.</summary>
    public int Deaths
    {
        get { return _deaths; }
        set { _deaths = value; }
    }

    /// <summary>Assistances.</summary>
    public int Assists
    {
        get { return _assists; }
        set { _assists = value; }
    }

    /// <summary>Sbires et monstres tués (CS).</summary>
    public int CreepScore
    {
        get { return _creepScore; }
        set { _creepScore = value; }
    }

    /// <summary>Part des kills de l'équipe où le joueur a participé, en pourcentage entier.</summary>
    public int KillParticipation
    {
        get { return _killParticipation; }
        set { _killParticipation = value; }
    }

    /// <summary>Durée de la partie, en secondes.</summary>
    public int DurationSeconds
    {
        get { return _durationSeconds; }
        set { _durationSeconds = value; }
    }

    /// <summary>Objets portés en fin de partie, la relique en dernier ; les emplacements vides sont absents.</summary>
    public List<int> ItemIds
    {
        get { return _itemIds; }
        set { _itemIds = value; }
    }

    /// <summary>Rune principale ; 0 si Riot ne la donne pas.</summary>
    public int KeystoneId
    {
        get { return _keystoneId; }
        set { _keystoneId = value; }
    }

    /// <summary>Les deux sorts d'invocateur.</summary>
    public List<int> SummonerSpellIds
    {
        get { return _summonerSpellIds; }
        set { _summonerSpellIds = value; }
    }

    /// <summary>Champions de l'équipe bleue, au format Riot.</summary>
    public List<string> BlueTeam
    {
        get { return _blueTeam; }
        set { _blueTeam = value; }
    }

    /// <summary>Champions de l'équipe rouge, au format Riot.</summary>
    public List<string> RedTeam
    {
        get { return _redTeam; }
        set { _redTeam = value; }
    }

    /// <summary>Chiffres et objets de l'adversaire de lane ; <c>null</c> s'il est inconnu, ou si la partie a été lue avant qu'on les garde.</summary>
    public OpponentDetails? Opponent
    {
        get { return _opponent; }
        set { _opponent = value; }
    }

    /// <summary>Initialise un détail vide.</summary>
    public MatchDetails()
    {
        _kills = 0;
        _deaths = 0;
        _assists = 0;
        _creepScore = 0;
        _killParticipation = 0;
        _durationSeconds = 0;
        _itemIds = new List<int>();
        _keystoneId = 0;
        _summonerSpellIds = new List<int>();
        _blueTeam = new List<string>();
        _redTeam = new List<string>();
        _opponent = null;
    }
}
