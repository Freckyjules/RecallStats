namespace RecallStats.Infrastructure.Riot;

/// <summary>Minute d'une chronologie : l'état de chaque joueur et les événements de la minute.</summary>
public class RiotTimelineFrameResponse
{
    private long _timestamp;
    private Dictionary<string, RiotParticipantFrameResponse> _participantFrames;
    private List<RiotTimelineEventResponse> _events;

    /// <summary>Moment du relevé, en millisecondes de partie.</summary>
    public long Timestamp
    {
        get { return _timestamp; }
        set { _timestamp = value; }
    }

    /// <summary>État de chaque joueur, par numéro de joueur.</summary>
    public Dictionary<string, RiotParticipantFrameResponse> ParticipantFrames
    {
        get { return _participantFrames; }
        set { _participantFrames = value; }
    }

    /// <summary>Événements de la minute.</summary>
    public List<RiotTimelineEventResponse> Events
    {
        get { return _events; }
        set { _events = value; }
    }

    /// <summary>Initialise une minute vide, pour la désérialisation.</summary>
    public RiotTimelineFrameResponse()
    {
        _timestamp = 0;
        _participantFrames = new Dictionary<string, RiotParticipantFrameResponse>();
        _events = new List<RiotTimelineEventResponse>();
    }
}
