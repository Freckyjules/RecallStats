namespace RecallStats.Infrastructure.Riot;

/// <summary>État d'un joueur à une minute de la chronologie ; seuls le niveau et les CS sont lus.</summary>
public class RiotParticipantFrameResponse
{
    private int _level;
    private int _minionsKilled;
    private int _jungleMinionsKilled;

    /// <summary>Niveau du joueur.</summary>
    public int Level
    {
        get { return _level; }
        set { _level = value; }
    }

    /// <summary>Sbires tués.</summary>
    public int MinionsKilled
    {
        get { return _minionsKilled; }
        set { _minionsKilled = value; }
    }

    /// <summary>Monstres de la jungle tués.</summary>
    public int JungleMinionsKilled
    {
        get { return _jungleMinionsKilled; }
        set { _jungleMinionsKilled = value; }
    }

    /// <summary>Initialise un état vide.</summary>
    public RiotParticipantFrameResponse()
    {
        _level = 0;
        _minionsKilled = 0;
        _jungleMinionsKilled = 0;
    }
}
