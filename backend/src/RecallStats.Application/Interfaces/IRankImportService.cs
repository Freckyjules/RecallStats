using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage de l'import d'un historique de rang.</summary>
public interface IRankImportService
{
    /// <summary>Remplace l'import précédent par les rangs antérieurs au premier relevé de l'application, file par file.</summary>
    /// <param name="request">L'historique lu.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le bilan, ou une erreur si aucun compte n'est suivi ou si un rang est inconnu.</returns>
    Task<Result<RankImportResultDto>> ImportAsync(RankImportRequestDto request, CancellationToken ct);
}
