using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage des statistiques du compte suivi.</summary>
public interface IPlayerStatsService
{
    /// <summary>Met à jour les statistiques auprès de Riot puis les renvoie pour la période demandée.</summary>
    /// <param name="query">La période choisie.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les statistiques ; si Riot ne répond pas, les dernières connues avec <see cref="PlayerStatsDto.RefreshFailed"/>.</returns>
    /// <exception cref="ExternalServiceUnavailableException">Riot ne répond pas et aucune statistique n'a jamais été chargée.</exception>
    Task<Result<PlayerStatsDto>> GetAsync(PlayerStatsQueryDto query, CancellationToken ct);

    /// <summary>Relève le rang d'un joueur suivi auprès de Riot ; un point n'est enregistré que si quelque chose a changé.</summary>
    /// <param name="account">Le joueur suivi.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <exception cref="ExternalServiceUnavailableException">Riot ne répond pas.</exception>
    Task SurveyAsync(TrackedAccount account, CancellationToken ct);
}
