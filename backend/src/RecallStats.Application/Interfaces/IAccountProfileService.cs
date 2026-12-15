using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage du profil affiché sur la carte du compte suivi.</summary>
public interface IAccountProfileService
{
    /// <summary>Rassemble le profil du compte affiché par l'appareil : icône et niveau chez Riot, champion le plus joué et historique gardé en local.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le profil, sans icône ni niveau si Riot ne répond pas ; l'erreur <c>TrackedAccount.NoneTracked</c> si l'appareil n'annonce aucun compte suivi.</returns>
    Task<Result<AccountProfileDto>> GetAsync(CancellationToken ct);
}
