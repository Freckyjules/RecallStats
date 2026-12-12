using System.ComponentModel.DataAnnotations;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Adversaire choisi ou corrigé à la main pendant la partie.</summary>
public class ChooseOpponentRequestDto
{
    private string _championId;
    private LaneRole? _role;

    /// <summary>Identifiant Riot du champion ennemi.</summary>
    [Required]
    [MaxLength(32)]
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Rôle du joueur, à préciser seulement quand le jeu ne le donne pas.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Initialise une demande vide, pour la désérialisation.</summary>
    public ChooseOpponentRequestDto()
    {
        _championId = string.Empty;
        _role = null;
    }
}
