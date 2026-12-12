using RecallStats.Domain.Entities;

namespace RecallStats.Application.Interfaces;

/// <summary>Joueur dont l'appareil demande les données : chaque appareil choisit le sien et l'annonce à chaque demande.</summary>
public interface IRequestedPlayer
{
    /// <summary>Retrouve, parmi les joueurs suivis, celui que l'appareil affiche.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le joueur, ou <c>null</c> si l'appareil n'en annonce pas ou si ce joueur n'est pas suivi.</returns>
    Task<TrackedAccount?> GetAsync(CancellationToken ct);
}
