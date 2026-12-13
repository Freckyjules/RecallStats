using RecallStats.Domain.Entities;

namespace RecallStats.Domain.Repositories;

/// <summary>Stockage des matchups dont on cherche les parties.</summary>
public interface ITopPlayerSearchRepository
{
    /// <summary>Lit toutes les recherches demandées, même anciennes.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les recherches.</returns>
    Task<IReadOnlyList<TopPlayerSearch>> GetAllAsync(CancellationToken ct);

    /// <summary>Enregistre une recherche, ou sa dernière demande si elle est déjà connue.</summary>
    /// <param name="search">La recherche.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Une tâche terminée quand la recherche est enregistrée.</returns>
    Task SaveAsync(TopPlayerSearch search, CancellationToken ct);
}
