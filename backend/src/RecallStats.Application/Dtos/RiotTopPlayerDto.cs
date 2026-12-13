namespace RecallStats.Application.Dtos;

/// <summary>Joueur lu dans le classement Master, Grandmaster ou Challenger.</summary>
public class RiotTopPlayerDto
{
    private string _puuid;
    private int _leaguePoints;

    /// <summary>Identifiant Riot du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>LP du joueur.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Initialise un joueur vide.</summary>
    public RiotTopPlayerDto()
    {
        _puuid = string.Empty;
        _leaguePoints = 0;
    }
}
