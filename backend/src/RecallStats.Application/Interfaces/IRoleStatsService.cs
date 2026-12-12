using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage des statistiques par rôle du compte suivi.</summary>
public interface IRoleStatsService
{
    /// <summary>Compte les parties et les victoires de chaque rôle, à partir des parties gardées en local.</summary>
    /// <param name="query">Le type de partie et la période.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les cinq rôles, ou une erreur si aucun compte n'est suivi ou si la période est invalide.</returns>
    Task<Result<RoleStatsDto>> GetAsync(RoleStatsQueryDto query, CancellationToken ct);
}
