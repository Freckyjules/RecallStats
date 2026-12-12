using System.ComponentModel.DataAnnotations;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Matchup demandé.</summary>
public class MatchupQueryDto
{
    private string _championId;
    private string _opponentId;
    private LaneRole _role;

    /// <summary>Champion du joueur, identifiant Riot.</summary>
    [Required]
    [MaxLength(32)]
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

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
    public MatchupQueryDto()
    {
        _championId = string.Empty;
        _opponentId = string.Empty;
        _role = LaneRole.Top;
    }
}
