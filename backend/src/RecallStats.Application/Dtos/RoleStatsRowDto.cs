using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Bilan d'un rôle.</summary>
public class RoleStatsRowDto
{
    private LaneRole _role;
    private string _roleLabel;
    private int _games;
    private int _wins;
    private double _winRate;

    /// <summary>Rôle concerné.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Libellé affiché (ex. « Mid »).</summary>
    public string RoleLabel
    {
        get { return _roleLabel; }
        set { _roleLabel = value; }
    }

    /// <summary>Nombre de parties ; 0 s'affiche « 0 partie », sans pourcentage.</summary>
    public int Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Nombre de victoires.</summary>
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

    /// <summary>Initialise un bilan vide.</summary>
    public RoleStatsRowDto()
    {
        _role = LaneRole.Top;
        _roleLabel = string.Empty;
        _games = 0;
        _wins = 0;
        _winRate = 0;
    }
}
