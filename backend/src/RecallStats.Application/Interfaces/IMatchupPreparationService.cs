using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage de la préparation d'un matchup, avant une partie.</summary>
public interface IMatchupPreparationService
{
    /// <summary>Réunit les matchups les plus joués, les difficiles et les points forts du compte affiché.</summary>
    /// <param name="query">Le nombre de matchups les plus joués voulu.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La vue d'ensemble, ou une erreur si aucun compte n'est suivi.</returns>
    Task<Result<MatchupOverviewDto>> GetOverviewAsync(MatchupOverviewQueryDto query, CancellationToken ct);

    /// <summary>Liste les champions du joueur déjà joués contre un adversaire, dans un rôle.</summary>
    /// <param name="query">L'adversaire et le rôle.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les résultats, les meilleurs d'abord ; une erreur si aucun compte n'est suivi ou si le champion n'existe pas.</returns>
    Task<Result<IReadOnlyList<MatchupSummaryDto>>> GetAgainstAsync(OpponentQueryDto query, CancellationToken ct);
}
