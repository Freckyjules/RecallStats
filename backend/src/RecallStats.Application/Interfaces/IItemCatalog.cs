using RecallStats.Application.Items;

namespace RecallStats.Application.Interfaces;

/// <summary>Liste des objets du jeu.</summary>
public interface IItemCatalog
{
    /// <summary>Donne tous les objets connus, y compris ceux retirés pendant la saison.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les objets par identifiant ; vide si la liste est indisponible.</returns>
    Task<IReadOnlyDictionary<int, CatalogItem>> GetAllAsync(CancellationToken ct);
}
