using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès aux parties classées déjà lues chez Riot.</summary>
public interface IRankedMatchRepository
{
    /// <summary>Filtre les parties déjà enregistrées pour un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="matchIds">Les identifiants de parties à vérifier.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Ceux des identifiants déjà enregistrés.</returns>
    Task<IReadOnlySet<string>> GetKnownIdsAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct);

    /// <summary>Lit une partie déjà enregistrée.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="matchId">Identifiant de la partie.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La partie, ou <c>null</c> si elle n'est pas encore enregistrée.</returns>
    Task<RankedMatch?> FindAsync(string puuid, string matchId, CancellationToken ct);

    /// <summary>Enregistre de nouvelles parties.</summary>
    /// <param name="matches">Les parties à enregistrer, absentes de la base.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task AddRangeAsync(IReadOnlyList<RankedMatch> matches, CancellationToken ct);

    /// <summary>Lit les parties d'un joueur dans une file, terminées dans l'intervalle donné.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">La file.</param>
    /// <param name="from">Début de l'intervalle, inclus.</param>
    /// <param name="to">Fin de l'intervalle, exclue.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, remakes compris.</returns>
    Task<IReadOnlyList<RankedMatch>> GetAsync(string puuid, RankedQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);
}
