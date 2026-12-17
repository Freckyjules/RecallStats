using RecallStats.Application.Items;

namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Classement des objets de Data Dragon, qui ne dit pas lui-même lesquels sont terminés.</summary>
public static class ItemCategories
{
    // Écarte les objets de quête des supports, presque gratuits ; le moins cher des autres objets terminés coûte 1500.
    private const int MinimumFinishedPrice = 1_500;

    private static readonly IReadOnlyList<string> _excludedTags = new List<string> { "Consumable", "Trinket" };

    /// <summary>Classe un objet.</summary>
    /// <param name="item">L'objet.</param>
    /// <param name="all">Tous les objets de la même version, par identifiant.</param>
    /// <returns>Sa place dans un build.</returns>
    public static ItemCategory Of(DataDragonItemResponse item, IReadOnlyDictionary<string, DataDragonItemResponse> all)
    {
        if (item.Tags.Intersect(_excludedTags).Any())
        {
            return ItemCategory.Consumable;
        }

        // Sans composant, c'est un objet de départ, un composant simple ou les bottes de base.
        if (!item.Gold.Purchasable || item.From.Count == 0)
        {
            return ItemCategory.Other;
        }

        if (IsBoots(item) || item.From.Any(id => all.TryGetValue(id, out DataDragonItemResponse? component) && IsBoots(component)))
        {
            return ItemCategory.Boots;
        }

        // Un objet qui se transforme en jeu a une suite, mais elle ne s'achète pas : il est bien terminé.
        bool isComponent = item.Into.Any(id => all.TryGetValue(id, out DataDragonItemResponse? next) && next.Gold.Purchasable);
        return isComponent || item.Gold.Total < MinimumFinishedPrice ? ItemCategory.Other : ItemCategory.Finished;
    }

    private static bool IsBoots(DataDragonItemResponse item) => item.Tags.Contains("Boots");
}
