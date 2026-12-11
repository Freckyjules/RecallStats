using System.ComponentModel.DataAnnotations;

namespace RecallStats.Application.Dtos;

/// <summary>Demande de déclaration du compte suivi.</summary>
public class TrackAccountRequestDto
{
    private string _riotId;
    private string _region;

    /// <summary>Riot ID saisi, au format <c>Nom#TAG</c> ; la casse n'a pas d'importance.</summary>
    [Required(AllowEmptyStrings = true)]
    [MaxLength(64)]
    public string RiotId
    {
        get { return _riotId; }
        set { _riotId = value; }
    }

    /// <summary>Code du serveur choisi (ex. <c>EUW</c>).</summary>
    [Required]
    [MaxLength(8)]
    public string Region
    {
        get { return _region; }
        set { _region = value; }
    }

    /// <summary>Initialise une demande vide, pour la désérialisation.</summary>
    public TrackAccountRequestDto()
    {
        _riotId = string.Empty;
        _region = string.Empty;
    }
}
