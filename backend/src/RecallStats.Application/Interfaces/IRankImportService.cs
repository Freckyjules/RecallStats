using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage de l'import d'un historique de rang.</summary>
public interface IRankImportService
{
    /// <summary>Ajoute les rangs antérieurs au premier relevé connu de chaque file.</summary>
    /// <param name="request">L'historique lu.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le bilan, ou une erreur si aucun compte n'est suivi ou si un rang est inconnu.</returns>
    Task<Result<RankImportResultDto>> ImportAsync(RankImportRequestDto request, CancellationToken ct);
}
