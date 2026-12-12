namespace RecallStats.Infrastructure.Riot;

/// <summary>Chronologie d'une partie (Match-v5).</summary>
public class RiotTimelineResponse
{
    private RiotTimelineInfoResponse _info;

    /// <summary>Contenu de la chronologie.</summary>
    public RiotTimelineInfoResponse Info
    {
        get { return _info; }
        set { _info = value; }
    }

    /// <summary>Initialise une chronologie vide, pour la désérialisation.</summary>
    public RiotTimelineResponse()
    {
        _info = new RiotTimelineInfoResponse();
    }
}
