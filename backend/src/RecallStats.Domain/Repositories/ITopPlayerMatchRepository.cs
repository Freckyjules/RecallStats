using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Repositories;

/// <summary>Stockage des parties des meilleurs joueurs.</summary>
public interface ITopPlayerMatchRepository
{
    /// <summary>Parties déjà lues d'un joueur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Ses parties, tous champions confondus.</returns>
    Task<IReadOnlyList<TopPlayerMatch>> GetReadAsync(string puuid, CancellationToken ct);

    /// <summary>Enregistre une partie lue.</summary>
    /// <param name="match">La partie.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Une tâche terminée quand la partie est enregistrée.</returns>
    Task AddAsync(TopPlayerMatch match, CancellationToken ct);

    /// <summary>Parties d'un matchup sur certains patchs, tous serveurs confondus, remakes exclus.</summary>
    /// <param name="championId">Champion joué.</param>
    /// <param name="opponentId">Champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="patches">Les patchs voulus.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, avec ou sans leurs objets.</returns>
    Task<IReadOnlyList<TopPlayerMatch>> GetMatchupAsync(string championId, string opponentId, LaneRole role, IReadOnlyList<string> patches, CancellationToken ct);

    /// <summary>Enregistre les objets achetés dans une partie.</summary>
    /// <param name="id">Identifiant technique de la partie.</param>
    /// <param name="itemIds">Les objets, dans l'ordre d'achat.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Une tâche terminée quand les objets sont enregistrés.</returns>
    Task SetPurchasedItemsAsync(int id, IReadOnlyList<int> itemIds, CancellationToken ct);

    /// <summary>Supprime les parties des patchs qui ne servent plus.</summary>
    /// <param name="patches">Les patchs à garder.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Une tâche terminée quand les parties sont supprimées.</returns>
    Task DeleteOtherPatchesAsync(IReadOnlyList<string> patches, CancellationToken ct);
}
