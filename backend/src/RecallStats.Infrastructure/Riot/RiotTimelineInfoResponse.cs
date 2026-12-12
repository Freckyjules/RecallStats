namespace RecallStats.Infrastructure.Riot;

/// <summary>Joueurs et événements d'une chronologie.</summary>
public class RiotTimelineInfoResponse
{
    private List<RiotTimelineParticipantResponse> _participants;
    private List<RiotTimelineFrameResponse> _frames;

    /// <summary>Les joueurs et leur numéro dans la partie.</summary>
    public List<RiotTimelineParticipantResponse> Participants
    {
        get { return _participants; }
        set { _participants = value; }
    }

    /// <summary>Les minutes de la partie.</summary>
    public List<RiotTimelineFrameResponse> Frames
    {
        get { return _frames; }
        set { _frames = value; }
    }

    /// <summary>Initialise un contenu vide, pour la désérialisation.</summary>
    public RiotTimelineInfoResponse()
    {
        _participants = new List<RiotTimelineParticipantResponse>();
        _frames = new List<RiotTimelineFrameResponse>();
    }
}
