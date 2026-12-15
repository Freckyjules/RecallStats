namespace RecallStats.Application.Dtos;

/// <summary>Joueur lu dans le classement, de Diamant I à Challenger.</summary>
public class RiotTopPlayerDto
{
    private string _puuid;
    private int _leaguePoints;
    private bool _isMaster;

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

    /// <summary>Indique que le joueur est Master, Grand Maître ou Challenger.</summary>
    public bool IsMaster
    {
        get { return _isMaster; }
        set { _isMaster = value; }
    }

    /// <summary>Initialise un joueur vide.</summary>
    public RiotTopPlayerDto()
    {
        _puuid = string.Empty;
        _leaguePoints = 0;
        _isMaster = false;
    }
}
