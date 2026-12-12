using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Lecture progressive des parties de la saison du compte suivi.</summary>
public interface IMatchSyncService
{
    /// <summary>Lit chez Riot un petit paquet de parties encore inconnues, les plus récentes d'abord, et les garde en local.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>L'avancement ; à rappeler tant qu'il reste des parties à lire.</returns>
    /// <exception cref="ExternalServiceUnavailableException">Riot ne répond pas ; les parties déjà lues sont gardées.</exception>
    Task<Result<MatchSyncDto>> SyncNextAsync(CancellationToken ct);
}
