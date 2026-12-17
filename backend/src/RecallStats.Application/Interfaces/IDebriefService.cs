using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage du débrief de partie.</summary>
public interface IDebriefService
{
    /// <summary>Prépare le débrief d'une partie : son résumé et les débriefs déjà faits sur le matchup.</summary>
    /// <param name="matchId">La partie.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le débrief, ou une erreur (aucun compte suivi, partie inconnue, pas d'adversaire de lane).</returns>
    Task<Result<DebriefDto>> GetAsync(string matchId, CancellationToken ct);

    /// <summary>Enregistre le débrief d'une partie ; le point clé devient une note du matchup.</summary>
    /// <param name="request">La partie, les notes et le point clé.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Rien, ou une erreur (débrief vide, note hors échelle, partie inconnue, déjà enregistré).</returns>
    Task<Result> SaveAsync(SaveDebriefRequestDto request, CancellationToken ct);
}
