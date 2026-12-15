namespace RecallStats.Application.Interfaces;

/// <summary>Images des icônes de profil des joueurs.</summary>
public interface IProfileIconCatalog
{
    /// <summary>Donne l'adresse de l'image d'une icône de profil, dans la version du jeu la plus récente.</summary>
    /// <param name="profileIconId">Numéro de l'icône chez Riot.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>L'adresse de l'image ; vide si la version du jeu n'a pas pu être lue.</returns>
    Task<string> GetUrlAsync(int profileIconId, CancellationToken ct);
}
