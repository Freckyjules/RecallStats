namespace RecallStats.Application.Dtos;

/// <summary>Détail d'une partie de la liste.</summary>
public class GameDetailsDto
{
    private int _kills;
    private int _deaths;
    private int _assists;
    private int _creepScore;
    private int _killParticipation;
    private int _durationSeconds;
    private List<ItemDto> _items;
    private IconDto? _keystone;
    private List<IconDto> _summonerSpells;
    private List<ChampionDto> _blueTeam;
    private List<ChampionDto> _redTeam;
    private GameOpponentDto? _opponent;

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

    /// <summary>Durée, en secondes.</summary>
    public int DurationSeconds
    {
        get { return _durationSeconds; }
        set { _durationSeconds = value; }
    }

    /// <summary>Objets portés en fin de partie, la relique en dernier.</summary>
    public List<ItemDto> Items
    {
        get { return _items; }
        set { _items = value; }
    }

    /// <summary>Rune principale ; <c>null</c> si elle est inconnue.</summary>
    public IconDto? Keystone
    {
        get { return _keystone; }
        set { _keystone = value; }
    }

    /// <summary>Sorts d'invocateur connus.</summary>
    public List<IconDto> SummonerSpells
    {
        get { return _summonerSpells; }
        set { _summonerSpells = value; }
    }

    /// <summary>Champions de l'équipe bleue.</summary>
    public List<ChampionDto> BlueTeam
    {
        get { return _blueTeam; }
        set { _blueTeam = value; }
    }

    /// <summary>Champions de l'équipe rouge.</summary>
    public List<ChampionDto> RedTeam
    {
        get { return _redTeam; }
        set { _redTeam = value; }
    }

    /// <summary>Chiffres et objets de l'adversaire de lane ; <c>null</c> s'ils sont inconnus.</summary>
    public GameOpponentDto? Opponent
    {
        get { return _opponent; }
        set { _opponent = value; }
    }

    /// <summary>Initialise un détail vide.</summary>
    public GameDetailsDto()
    {
        _kills = 0;
        _deaths = 0;
        _assists = 0;
        _creepScore = 0;
        _killParticipation = 0;
        _durationSeconds = 0;
        _items = new List<ItemDto>();
        _keystone = null;
        _summonerSpells = new List<IconDto>();
        _blueTeam = new List<ChampionDto>();
        _redTeam = new List<ChampionDto>();
        _opponent = null;
    }
}
