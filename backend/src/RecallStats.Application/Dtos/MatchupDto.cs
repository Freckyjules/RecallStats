using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Matchup dans un rôle, avec l'historique du compte suivi.</summary>
public class MatchupDto
{
    private ChampionDto _champion;
    private ChampionDto _opponent;
    private LaneRole _role;
    private string _roleLabel;
    private int _games;
    private int _wins;
    private double _winRate;
    private double? _averageKills;
    private double? _averageDeaths;
    private double? _averageAssists;
    private double? _averageCreepScoreGapAt15;
    private DebriefHistoryDto _history;
    private MatchupItemsDto _items;

    /// <summary>Champion du joueur.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Champion adverse.</summary>
    public ChampionDto Opponent
    {
        get { return _opponent; }
        set { _opponent = value; }
    }

    /// <summary>Rôle dans lequel le matchup est joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Libellé du rôle (ex. « Mid »).</summary>
    public string RoleLabel
    {
        get { return _roleLabel; }
        set { _roleLabel = value; }
    }

    /// <summary>Parties déjà jouées sur ce matchup, toutes files confondues ; 0 pour un premier matchup.</summary>
    public int Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Victoires sur ces parties.</summary>
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Pourcentage de victoires, arrondi à un chiffre après la virgule.</summary>
    public double WinRate
    {
        get { return _winRate; }
        set { _winRate = value; }
    }

    /// <summary>Objets les plus joués sur ce matchup.</summary>
    public MatchupItemsDto Items
    {
        get { return _items; }
        set { _items = value; }
    }

    /// <summary>Ennemis tués en moyenne, sur les parties dont Riot a donné le détail ; <c>null</c> sans détail.</summary>
    public double? AverageKills
    {
        get { return _averageKills; }
        set { _averageKills = value; }
    }

    /// <summary>Morts en moyenne ; <c>null</c> sans détail.</summary>
    public double? AverageDeaths
    {
        get { return _averageDeaths; }
        set { _averageDeaths = value; }
    }

    /// <summary>Assistances en moyenne ; <c>null</c> sans détail.</summary>
    public double? AverageAssists
    {
        get { return _averageAssists; }
        set { _averageAssists = value; }
    }

    /// <summary>Écart moyen de CS avec l'adversaire à 15 min, sur les parties déjà relues ; <c>null</c> sans aucune.</summary>
    public double? AverageCreepScoreGapAt15
    {
        get { return _averageCreepScoreGapAt15; }
        set { _averageCreepScoreGapAt15 = value; }
    }

    /// <summary>Historique des débriefs du matchup : nombre, résultats et moyenne de chaque critère.</summary>
    public DebriefHistoryDto History
    {
        get { return _history; }
        set { _history = value; }
    }

    /// <summary>Initialise un matchup vide.</summary>
    public MatchupDto()
    {
        _champion = new ChampionDto();
        _opponent = new ChampionDto();
        _role = LaneRole.Top;
        _roleLabel = string.Empty;
        _games = 0;
        _wins = 0;
        _winRate = 0;
        _averageKills = null;
        _averageDeaths = null;
        _averageAssists = null;
        _averageCreepScoreGapAt15 = null;
        _history = new DebriefHistoryDto();
        _items = new MatchupItemsDto();
    }
}
