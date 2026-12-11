using RecallStats.Domain.Entities;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès au dernier état connu des files classées d'un joueur.</summary>
public interface IRankedQueueStatsRepository
{
    /// <summary>Lit le dernier état connu des files classées d'un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les files connues, vide si aucune statistique n'a encore été chargée.</returns>
    Task<IReadOnlyList<RankedQueueStats>> GetAsync(string puuid, CancellationToken ct);

    /// <summary>Remplace l'état connu des files classées d'un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="stats">Le nouvel état de chaque file.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task ReplaceAsync(string puuid, IReadOnlyList<RankedQueueStats> stats, CancellationToken ct);
}
