using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Lecture des meilleurs joueurs et de leurs parties chez Riot, séparée de celle des joueurs suivis pour ne pas la gêner en cas de panne.</summary>
public interface IRiotTopPlayerClient : IRiotStatsClient
{
    /// <summary>Lit tous les joueurs Master, Grandmaster et Challenger en Solo/Duo.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<IReadOnlyList<RiotTopPlayerDto>> GetTopPlayersAsync(string region, CancellationToken ct);

    /// <summary>Lit les champions les plus joués d'un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="region">Code du serveur.</param>
    /// <param name="count">Nombre de champions.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les champions, du plus joué au moins joué.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<IReadOnlyList<RiotChampionMasteryDto>> GetMostPlayedChampionsAsync(string puuid, string region, int count, CancellationToken ct);
}
