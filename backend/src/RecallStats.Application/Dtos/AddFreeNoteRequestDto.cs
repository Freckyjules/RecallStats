using System.ComponentModel.DataAnnotations;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Note libre à écrire sur un matchup, hors partie.</summary>
public class AddFreeNoteRequestDto
{
    private string _championId;
    private string _opponentId;
    private LaneRole _role;
    private string _text;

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

    /// <summary>Texte saisi ; coupé à 500 caractères.</summary>
    public string Text
    {
        get { return _text; }
        set { _text = value; }
    }

    /// <summary>Initialise une demande vide, pour la désérialisation.</summary>
    public AddFreeNoteRequestDto()
    {
        _championId = string.Empty;
        _opponentId = string.Empty;
        _role = LaneRole.Top;
        _text = string.Empty;
    }
}
