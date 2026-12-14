using System.ComponentModel.DataAnnotations;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Adversaire cherché, sans avoir choisi son propre champion.</summary>
public class OpponentQueryDto
{
    private string _opponentId;
    private LaneRole _role;

    /// <summary>Champion adverse, identifiant Riot.</summary>
    [Required]
    [MaxLength(32)]
    public string OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Rôle.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Initialise une demande vide.</summary>
    public OpponentQueryDto()
    {
        _opponentId = string.Empty;
        _role = LaneRole.Top;
    }
}
