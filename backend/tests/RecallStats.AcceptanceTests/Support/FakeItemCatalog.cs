using RecallStats.Application.Interfaces;
using RecallStats.Application.Items;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux catalogue : quelques objets, sans appeler Data Dragon.</summary>
public class FakeItemCatalog : IItemCatalog
{
    private static readonly IReadOnlyDictionary<int, CatalogItem> _items = new List<CatalogItem>
    {
        Item(1001, "Bottes", ItemCategory.Other),
        Item(1056, "Anneau de Doran", ItemCategory.Other),
        Item(2139, "Élixir de sorcellerie", ItemCategory.Consumable),
        Item(3802, "Chapitre perdu", ItemCategory.Other),
        Item(3020, "Chaussures de sorcier", ItemCategory.Boots),
        Item(3111, "Sandales de Mercure", ItemCategory.Boots),
        Item(3175, "Chaussures de lanceur de sorts", ItemCategory.Boots),
        Item(3089, "Coiffe de Rabadon", ItemCategory.Finished),
        Item(3102, "Voile de la banshee", ItemCategory.Finished),
        Item(3118, "Malfaisance", ItemCategory.Finished),
        Item(3135, "Bâton du vide", ItemCategory.Finished),
        Item(3157, "Sablier de Zhonya", ItemCategory.Finished),
        Item(3165, "Morellonomicon", ItemCategory.Finished),
        Item(4645, "Flamme-ombre", ItemCategory.Finished)
    }.ToDictionary(i => i.Id);

    /// <summary>Retrouve l'identifiant d'un objet par son nom.</summary>
    /// <param name="name">Le nom français.</param>
    /// <returns>L'identifiant.</returns>
    public static int IdOf(string name) => _items.Values.Single(i => i.Name == name).Id;

    /// <inheritdoc />
    public Task<IReadOnlyDictionary<int, CatalogItem>> GetAllAsync(CancellationToken ct) => Task.FromResult(_items);

    private static CatalogItem Item(int id, string name, ItemCategory category) => new CatalogItem { Id = id, Name = name, Category = category };
}
