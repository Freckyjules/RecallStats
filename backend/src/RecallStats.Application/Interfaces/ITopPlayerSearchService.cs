namespace RecallStats.Application.Interfaces;

/// <summary>Recherche des parties des meilleurs joueurs sur les matchups demandés.</summary>
public interface ITopPlayerSearchService
{
    /// <summary>Avance d'une lecture la recherche du dernier matchup demandé qui n'est pas terminé.</summary>
    /// <param name="region">Code du serveur où chercher.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns><c>false</c> s'il n'y a rien à faire pour l'instant, ou si Riot ne répond pas.</returns>
    Task<bool> SearchNextAsync(string region, CancellationToken ct);
}
