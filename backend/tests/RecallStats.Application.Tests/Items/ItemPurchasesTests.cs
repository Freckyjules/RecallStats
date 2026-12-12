using RecallStats.Application.Dtos;
using RecallStats.Application.Items;

namespace RecallStats.Application.Tests.Items;

/// <summary>Tests de <see cref="ItemPurchases"/>.</summary>
public class ItemPurchasesTests
{
    /// <summary>Annuler retire le dernier achat de cet objet, pas les précédents ; une annulation sans achat est ignorée.</summary>
    [Fact]
    public void Kept_ShouldRemoveLastPurchase_WhenItIsUndone()
    {
        List<RiotItemEventDto> events = new List<RiotItemEventDto> { Event(1, false), Event(2, false), Event(1, false), Event(1, true), Event(9, true), Event(3, false) };

        List<int> kept = ItemPurchases.Kept(events);

        Assert.Equal(new List<int> { 1, 2, 3 }, kept);
    }

    private static RiotItemEventDto Event(int itemId, bool isUndo) => new RiotItemEventDto { ItemId = itemId, IsUndo = isUndo };
}
