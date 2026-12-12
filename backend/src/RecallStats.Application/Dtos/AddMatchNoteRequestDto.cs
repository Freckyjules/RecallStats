using System.ComponentModel.DataAnnotations;

namespace RecallStats.Application.Dtos;

/// <summary>Note à écrire sur une partie terminée.</summary>
public class AddMatchNoteRequestDto
{
    private string _matchId;
    private string? _opponentId;
    private string _text;

    /// <summary>Partie concernée.</summary>
    [Required]
    [MaxLength(32)]
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Adversaire corrigé à la main pendant la partie ; <c>null</c> pour l'adversaire de lane connu de Riot.</summary>
    [MaxLength(32)]
    public string? OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Texte saisi ; coupé à 500 caractères.</summary>
    public string Text
    {
        get { return _text; }
        set { _text = value; }
    }

    /// <summary>Initialise une demande vide, pour la désérialisation.</summary>
    public AddMatchNoteRequestDto()
    {
        _matchId = string.Empty;
        _opponentId = null;
        _text = string.Empty;
    }
}
