using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Recherche de comptes League of Legends auprès de Riot.</summary>
public interface IRiotAccountClient
{
    /// <summary>Cherche un compte par son Riot ID et vérifie qu'il a déjà joué à League of Legends sur le serveur donné.</summary>
    /// <param name="gameName">Nom du Riot ID, quelle que soit sa casse.</param>
    /// <param name="tagLine">Tag du Riot ID, quelle que soit sa casse.</param>
    /// <param name="region">Code du serveur (ex. <c>EUW</c>).</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le compte, ou <c>null</c> s'il n'existe pas ou n'a jamais joué sur ce serveur.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<RiotAccountDto?> FindLeagueAccountAsync(string gameName, string tagLine, string region, CancellationToken ct);

    /// <summary>Lit le profil d'invocateur d'un joueur sur un serveur : son icône et son niveau.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="region">Code du serveur (ex. <c>EUW</c>).</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le profil, ou <c>null</c> si Riot ne connaît pas ce joueur sur ce serveur.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ou refuse la demande.</exception>
    Task<RiotSummonerDto?> GetSummonerAsync(string puuid, string region, CancellationToken ct);
}
