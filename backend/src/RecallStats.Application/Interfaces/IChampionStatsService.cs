using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage des statistiques par champion du compte suivi.</summary>
public interface IChampionStatsService
{
    /// <summary>Compte les parties, et les victoires de chaque champion joué, à partir des parties gardées en local.</summary>
    /// <param name="query">Le type de partie et la période.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les champions joués, ou une erreur si aucun compte n'est suivi ou si la période est invalide.</returns>
    Task<Result<ChampionStatsDto>> GetAsync(ChampionStatsQueryDto query, CancellationToken ct);
}
