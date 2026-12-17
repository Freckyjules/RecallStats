using System.Text.Json;
using RecallStats.Application.Items;
using RecallStats.Infrastructure.DataDragon;

namespace RecallStats.Infrastructure.Tests.DataDragon;

/// <summary>Tests de <see cref="ItemCategories"/>, sur des objets réels du patch 16.24.</summary>
public class ItemCategoriesTests
{
    private const string Items = """
        { "data": {
          "1001": { "name": "Bottes", "into": [ "3020" ], "tags": [ "Boots" ], "gold": { "total": 300, "purchasable": true } },
          "1056": { "name": "Anneau de Doran", "tags": [ "SpellDamage" ], "gold": { "total": 400, "purchasable": true } },
          "3802": { "name": "Chapitre perdu", "from": [ "1027" ], "into": [ "3118" ], "tags": [ "Mana" ], "gold": { "total": 1200, "purchasable": true } },
          "3118": { "name": "Malfaisance", "from": [ "3802" ], "tags": [ "SpellDamage" ], "gold": { "total": 2700, "purchasable": true } },
          "3020": { "name": "Chaussures de sorcier", "from": [ "1001" ], "into": [ "3175" ], "tags": [ "Boots" ], "gold": { "total": 1100, "purchasable": true } },
          "3006": { "name": "Jambières du berzerker", "from": [ "1001" ], "into": [ "3172" ], "tags": [ "Boots" ], "gold": { "total": 1100, "purchasable": true } },
          "3172": { "name": "Jambières de métal", "from": [ "3006" ], "tags": [ "AttackSpeed" ], "gold": { "total": 1100, "purchasable": true } },
          "2526": { "name": "Diadème des murmures", "from": [ "3802" ], "into": [ "2530" ], "tags": [ "Mana" ], "gold": { "total": 2250, "purchasable": true } },
          "2530": { "name": "Diadème transformé", "from": [ "2526" ], "tags": [ "Mana" ], "gold": { "total": 2250, "purchasable": false } },
          "3870": { "name": "Rêve éveillé", "from": [ "3867" ], "tags": [ "GoldPer" ], "gold": { "total": 400, "purchasable": true } },
          "2139": { "name": "Élixir de sorcellerie", "tags": [ "Consumable" ], "gold": { "total": 500, "purchasable": true } }
        } }
        """;

    /// <summary>Data Dragon ne dit pas quels objets sont terminés : le classement se déduit de leur fabrication et de leur prix.</summary>
    /// <param name="id">L'objet.</param>
    /// <param name="expected">Sa place attendue dans un build.</param>
    [Theory]
    [InlineData("1001", ItemCategory.Other)]
    [InlineData("1056", ItemCategory.Other)]
    [InlineData("3802", ItemCategory.Other)]
    [InlineData("3870", ItemCategory.Other)]
    [InlineData("2139", ItemCategory.Consumable)]
    [InlineData("3118", ItemCategory.Finished)]
    [InlineData("2526", ItemCategory.Finished)]
    [InlineData("3020", ItemCategory.Boots)]
    [InlineData("3172", ItemCategory.Boots)]
    public void Of_ShouldClassifyItem(string id, ItemCategory expected)
    {
        DataDragonItemsResponse file = JsonSerializer.Deserialize<DataDragonItemsResponse>(Items, JsonSerializerOptions.Web) ?? new DataDragonItemsResponse();

        ItemCategory category = ItemCategories.Of(file.Data[id], file.Data);

        Assert.Equal(expected, category);
    }
}
