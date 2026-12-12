namespace RecallStats.Infrastructure.Riot;

/// <summary>Joueur d'une chronologie.</summary>
public class RiotTimelineParticipantResponse
{
    private int _participantId;
    private string _puuid;

    /// <summary>Numéro du joueur dans la partie.</summary>
    public int ParticipantId
    {
        get { return _participantId; }
        set { _participantId = value; }
    }

    /// <summary>Identifiant Riot du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Initialise un joueur vide, pour la désérialisation.</summary>
    public RiotTimelineParticipantResponse()
    {
        _participantId = 0;
        _puuid = string.Empty;
    }
}
