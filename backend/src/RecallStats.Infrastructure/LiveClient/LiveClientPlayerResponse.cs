namespace RecallStats.Infrastructure.LiveClient;

/// <summary>Joueur de la partie, dans la réponse du jeu.</summary>
public class LiveClientPlayerResponse
{
    private string? _riotId;
    private string? _summonerName;
    private string _championName;
    private string _rawChampionName;
    private string _team;
    private string _position;

    /// <summary>Riot ID complet.</summary>
    public string? RiotId
    {
        get { return _riotId; }
        set { _riotId = value; }
    }

    /// <summary>Ancien champ d'identité.</summary>
    public string? SummonerName
    {
        get { return _summonerName; }
        set { _summonerName = value; }
    }

    /// <summary>Nom du champion dans la langue du jeu.</summary>
    public string ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Clé interne, qui contient l'identifiant du champion.</summary>
    public string RawChampionName
    {
        get { return _rawChampionName; }
        set { _rawChampionName = value; }
    }

    /// <summary>Équipe (<c>ORDER</c> ou <c>CHAOS</c>).</summary>
    public string Team
    {
        get { return _team; }
        set { _team = value; }
    }

    /// <summary>Position (ex. <c>MIDDLE</c>) ; vide quand le mode n'en attribue pas.</summary>
    public string Position
    {
        get { return _position; }
        set { _position = value; }
    }

    /// <summary>Initialise un joueur vide, pour la désérialisation.</summary>
    public LiveClientPlayerResponse()
    {
        _riotId = null;
        _summonerName = null;
        _championName = string.Empty;
        _rawChampionName = string.Empty;
        _team = string.Empty;
        _position = string.Empty;
    }
}
