using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage de l'évolution du rang du compte suivi.</summary>
public interface IRankHistoryService
{
    /// <summary>Construit la courbe d'évolution du rang à partir des relevés enregistrés ; n'interroge pas Riot.</summary>
    /// <param name="query">La file, la granularité et la période.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La courbe, ou une erreur si aucun compte n'est suivi ou si la période est invalide.</returns>
    Task<Result<RankHistoryDto>> GetAsync(RankHistoryQueryDto query, CancellationToken ct);
}
