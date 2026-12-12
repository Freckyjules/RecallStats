using RecallStats.Application.Dtos;

namespace RecallStats.Application.Items;

/// <summary>Achats d'une partie, une fois les annulations appliquées.</summary>
public static class ItemPurchases
{
    /// <summary>Retire les achats annulés ; un objet vendu plus tard reste, car il a bien été joué à ce moment-là.</summary>
    /// <param name="events">Les achats et annulations, dans l'ordre.</param>
    /// <returns>Les identifiants des objets vraiment achetés, dans l'ordre.</returns>
    public static List<int> Kept(IReadOnlyList<RiotItemEventDto> events)
    {
        List<int> purchases = new List<int>();
        foreach (RiotItemEventDto itemEvent in events)
        {
            if (!itemEvent.IsUndo)
            {
                purchases.Add(itemEvent.ItemId);
                continue;
            }

            int last = purchases.LastIndexOf(itemEvent.ItemId);
            if (last >= 0)
            {
                purchases.RemoveAt(last);
            }
        }

        return purchases;
    }
}
