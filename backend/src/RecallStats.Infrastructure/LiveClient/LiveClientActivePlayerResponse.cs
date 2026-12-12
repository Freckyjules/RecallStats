namespace RecallStats.Infrastructure.LiveClient;

/// <summary>Joueur de cette machine, dans la réponse du jeu.</summary>
public class LiveClientActivePlayerResponse
{
    private string? _riotId;
    private string? _summonerName;

    /// <summary>Riot ID complet (ex. <c>Zephyr#EUW</c>) ; absent en spectateur.</summary>
    public string? RiotId
    {
        get { return _riotId; }
        set { _riotId = value; }
    }

    /// <summary>Ancien champ d'identité, qui porte le Riot ID selon les versions du jeu.</summary>
    public string? SummonerName
    {
        get { return _summonerName; }
        set { _summonerName = value; }
    }

    /// <summary>Initialise un joueur vide, pour la désérialisation.</summary>
    public LiveClientActivePlayerResponse()
    {
        _riotId = null;
        _summonerName = null;
    }
}
