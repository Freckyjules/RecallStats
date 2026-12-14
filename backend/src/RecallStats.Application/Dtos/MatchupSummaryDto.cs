using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Résultat du joueur sur un matchup, pour une liste.</summary>
public class MatchupSummaryDto
{
    private ChampionDto _champion;
    private ChampionDto _opponent;
    private LaneRole _role;
    private string _roleLabel;
    private int _games;
    private int _wins;
    private double _winRate;
    private int _notesCount;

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

    /// <summary>Rôle joué.</summary>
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

    /// <summary>Parties jouées, toutes files confondues, remakes exclus.</summary>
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

    /// <summary>Notes écrites sur ce matchup.</summary>
    public int NotesCount
    {
        get { return _notesCount; }
        set { _notesCount = value; }
    }

    /// <summary>Initialise un résultat vide.</summary>
    public MatchupSummaryDto()
    {
        _champion = new ChampionDto();
        _opponent = new ChampionDto();
        _role = LaneRole.Top;
        _roleLabel = string.Empty;
        _games = 0;
        _wins = 0;
        _winRate = 0;
        _notesCount = 0;
    }
}
