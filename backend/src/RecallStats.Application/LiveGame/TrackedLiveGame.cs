namespace RecallStats.Application.LiveGame;

/// <summary>Partie suivie en mémoire, de sa détection à sa fin.</summary>
public class TrackedLiveGame
{
    private string _puuid;
    private string _championId;
    private DateTimeOffset _startedAt;
    private DateTimeOffset _lastSeenAt;

    /// <summary>Compte qui joue la partie.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Champion joué.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Début de la partie, déduit du temps de jeu.</summary>
    public DateTimeOffset StartedAt
    {
        get { return _startedAt; }
        set { _startedAt = value; }
    }

    /// <summary>Dernière fois que le client a annoncé cette partie.</summary>
    public DateTimeOffset LastSeenAt
    {
        get { return _lastSeenAt; }
        set { _lastSeenAt = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public TrackedLiveGame()
    {
        _puuid = string.Empty;
        _championId = string.Empty;
        _startedAt = DateTimeOffset.MinValue;
        _lastSeenAt = DateTimeOffset.MinValue;
    }
}
