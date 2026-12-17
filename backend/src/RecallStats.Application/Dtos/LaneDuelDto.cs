namespace RecallStats.Application.Dtos;

/// <summary>Déroulé d'une partie vu du duel de lane : relevés minute par minute et kills entre les deux joueurs.</summary>
public class LaneDuelDto
{
    private List<LaneDuelFrameDto> _frames;
    private List<LaneDuelKillDto> _kills;

    /// <summary>Relevés, une minute après l'autre.</summary>
    public List<LaneDuelFrameDto> Frames
    {
        get { return _frames; }
        set { _frames = value; }
    }

    /// <summary>Kills entre le joueur et son adversaire, dans l'ordre.</summary>
    public List<LaneDuelKillDto> Kills
    {
        get { return _kills; }
        set { _kills = value; }
    }

    /// <summary>Initialise un déroulé vide.</summary>
    public LaneDuelDto()
    {
        _frames = new List<LaneDuelFrameDto>();
        _kills = new List<LaneDuelKillDto>();
    }
}
