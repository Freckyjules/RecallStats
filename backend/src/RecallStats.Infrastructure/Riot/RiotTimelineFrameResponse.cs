namespace RecallStats.Infrastructure.Riot;

/// <summary>Minute d'une chronologie.</summary>
public class RiotTimelineFrameResponse
{
    private List<RiotTimelineEventResponse> _events;

    /// <summary>Les événements, dans l'ordre.</summary>
    public List<RiotTimelineEventResponse> Events
    {
        get { return _events; }
        set { _events = value; }
    }

    /// <summary>Initialise une minute vide, pour la désérialisation.</summary>
    public RiotTimelineFrameResponse()
    {
        _events = new List<RiotTimelineEventResponse>();
    }
}
