using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Interfaces;

/// <summary>Lecture du classement et des parties d'un joueur chez Riot.</summary>
public interface IRiotStatsClient
{
    /// <summary>Lit le classement du moment dans les files classées.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="region">Code du serveur (ex. <c>EUW</c>).</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Un classement par file où le joueur est classé ; une file absente est « Non classé ».</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<IReadOnlyList<RiotLeagueEntryDto>> GetLeagueEntriesAsync(string puuid, string region, CancellationToken ct);

    /// <summary>Liste les parties d'un type donné terminées dans un intervalle.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="region">Code du serveur.</param>
    /// <param name="queue">Le type de partie.</param>
    /// <param name="from">Début de l'intervalle, inclus.</param>
    /// <param name="to">Fin de l'intervalle, exclue.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les identifiants des parties, de la plus récente à la plus ancienne.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, MatchQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    /// <summary>Lit le détail d'une partie, du point de vue d'un joueur.</summary>
    /// <param name="matchId">Identifiant de la partie.</param>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="region">Code du serveur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La partie, ou <c>null</c> si Riot ne la connaît plus ou si le joueur n'y figure pas.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<RiotMatchDto?> GetMatchAsync(string matchId, string puuid, string region, CancellationToken ct);

    /// <summary>Lit les achats d'un joueur dans la chronologie d'une partie (Match-v5).</summary>
    /// <param name="matchId">L'identifiant Riot de la partie.</param>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="region">Code du serveur du joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les achats et leurs annulations, dans l'ordre ; vide si Riot n'a pas la chronologie.</returns>
    Task<IReadOnlyList<RiotItemEventDto>> GetItemEventsAsync(string matchId, string puuid, string region, CancellationToken ct);

    /// <summary>Lit le déroulé du duel de lane d'une partie : relevés minute par minute et kills entre les deux joueurs.</summary>
    /// <param name="matchId">La partie.</param>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="opponentChampionName">Le champion de son adversaire de lane.</param>
    /// <param name="region">Serveur du joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le duel, ou <c>null</c> si Riot ne connaît pas la partie ou si l'adversaire n'y est pas.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas.</exception>
    Task<LaneDuelDto?> GetLaneDuelAsync(string matchId, string puuid, string opponentChampionName, string region, CancellationToken ct);
}
