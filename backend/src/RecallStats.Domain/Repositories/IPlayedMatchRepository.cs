using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès aux parties déjà lues chez Riot.</summary>
public interface IPlayedMatchRepository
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
    Task<PlayedMatch?> FindAsync(string puuid, string matchId, CancellationToken ct);

    /// <summary>Enregistre de nouvelles parties.</summary>
    /// <param name="matches">Les parties à enregistrer ; celles déjà en base sont ignorées.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task AddRangeAsync(IReadOnlyList<PlayedMatch> matches, CancellationToken ct);

    /// <summary>Lit les parties d'un joueur sur un matchup, tous types confondus, de la plus récente à la plus ancienne.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="championId">Champion du joueur, sans tenir compte de la casse.</param>
    /// <param name="opponentId">Champion ennemi du même rôle, sans tenir compte de la casse.</param>
    /// <param name="role">Le rôle joué.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, remakes compris.</returns>
    Task<IReadOnlyList<PlayedMatch>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct);

    /// <summary>Lit les dernières parties d'un joueur qui ont un rôle et un adversaire de lane, remakes exclus.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="count">Nombre maximal de parties.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, de la plus récente à la plus ancienne.</returns>
    Task<IReadOnlyList<PlayedMatch>> GetRecentAsync(string puuid, int count, CancellationToken ct);

    /// <summary>Lit les parties d'un joueur terminées dans l'intervalle donné.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">Le type de partie ; <c>null</c> pour tous.</param>
    /// <param name="from">Début de l'intervalle, inclus.</param>
    /// <param name="to">Fin de l'intervalle, exclue.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, remakes compris.</returns>
    Task<IReadOnlyList<PlayedMatch>> GetAsync(string puuid, MatchQueue? queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);

    /// <summary>Lit les dernières parties d'un joueur, remakes compris.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">Le type de partie ; <c>null</c> pour tous.</param>
    /// <param name="count">Nombre maximal de parties.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, de la plus récente à la plus ancienne.</returns>
    Task<IReadOnlyList<PlayedMatch>> GetLatestAsync(string puuid, MatchQueue? queue, int count, CancellationToken ct);

    /// <summary>Lit les dernières parties d'un joueur sur un matchup, toutes files confondues, remakes compris.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="championId">Son champion, au format Riot.</param>
    /// <param name="opponentId">Le champion adverse de lane, au format Riot.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="count">Nombre maximal de parties.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, de la plus récente à la plus ancienne.</returns>
    Task<IReadOnlyList<PlayedMatch>> GetLatestOfMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, int count, CancellationToken ct);

    /// <summary>Enregistre le détail d'une partie déjà connue.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="matchId">L'identifiant Riot de la partie.</param>
    /// <param name="details">Le détail.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task SetDetailsAsync(string puuid, string matchId, MatchDetails details, CancellationToken ct);

    /// <summary>Fait le bilan d'un joueur sur chaque matchup joué, toutes files confondues, remakes exclus.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Un bilan par matchup et par rôle, sans ordre particulier ; un champion écrit avec deux casses donne deux bilans.</returns>
    Task<IReadOnlyList<MatchupRecord>> GetMatchupRecordsAsync(string puuid, CancellationToken ct);

    /// <summary>Compte les parties avec un adversaire de lane, remakes exclus : celles dont les objets sont utiles.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="withoutItemsOnly">Ne compter que celles dont les objets ne sont pas encore lus.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le nombre de parties.</returns>
    Task<int> CountLaneMatchesAsync(string puuid, bool withoutItemsOnly, CancellationToken ct);

    /// <summary>Compte toutes les parties enregistrées d'un joueur, toutes files confondues, remakes exclus.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le nombre de parties.</returns>
    Task<int> CountAsync(string puuid, CancellationToken ct);

    /// <summary>Cherche le champion le plus joué par un joueur, toutes files confondues, remakes exclus.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le champion au format Riot ; <c>null</c> si aucune partie n'est enregistrée. À égalité, le premier par ordre alphabétique.</returns>
    Task<string?> GetMostPlayedChampionAsync(string puuid, CancellationToken ct);

    /// <summary>Liste les parties dont les objets restent à lire, de la plus récente à la plus ancienne.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="count">Nombre maximal de parties.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les identifiants Riot des parties.</returns>
    Task<IReadOnlyList<string>> GetIdsWithoutItemsAsync(string puuid, int count, CancellationToken ct);

    /// <summary>Enregistre les objets achetés dans une partie déjà connue.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="matchId">L'identifiant Riot de la partie.</param>
    /// <param name="itemIds">Les objets achetés, dans l'ordre.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task SetPurchasedItemsAsync(string puuid, string matchId, IReadOnlyList<int> itemIds, CancellationToken ct);

    /// <summary>Liste les parties de lane dont l'écart de CS à 15 min n'a pas encore été lu, des plus récentes aux plus anciennes.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="count">Nombre au plus.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties à lire.</returns>
    Task<IReadOnlyList<PlayedMatch>> GetWithoutLaneGapAsync(string puuid, int count, CancellationToken ct);

    /// <summary>Garde l'écart de CS à 15 min d'une partie, et note qu'il a été lu.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="matchId">La partie.</param>
    /// <param name="gap">L'écart, ou <c>null</c> s'il n'a pas pu être calculé.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task SetLaneGapAsync(string puuid, string matchId, int? gap, CancellationToken ct);
}
