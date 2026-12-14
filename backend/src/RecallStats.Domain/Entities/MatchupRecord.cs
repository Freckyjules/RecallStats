using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Bilan d'un joueur sur un matchup, dans un rôle, remakes exclus.</summary>
public class MatchupRecord
{
    private string _championId;
    private string _opponentId;
    private LaneRole _role;
    private int _games;
    private int _wins;

    /// <summary>Champion du joueur.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Champion adverse.</summary>
    public string OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Rôle joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Parties jouées, toutes files confondues.</summary>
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

    /// <summary>Initialise un bilan vide.</summary>
    public MatchupRecord()
    {
        _championId = string.Empty;
        _opponentId = string.Empty;
        _role = LaneRole.Top;
        _games = 0;
        _wins = 0;
    }
}
