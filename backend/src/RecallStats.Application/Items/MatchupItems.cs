using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Items;

/// <summary>Calcul des objets les plus joués sur un matchup.</summary>
public static class MatchupItems
{
    private const int BuildLength = 3;
    private const int TopCount = 3;

    // Sous ce nombre, une seule partie change le résultat de plus de 10 points.
    private const int ReliableGames = 10;

    /// <summary>Calcule les objets de départ, les enchaînements, les objets de fin et les chaussures les plus joués.</summary>
    /// <param name="matches">Les parties du matchup, remakes exclus.</param>
    /// <param name="catalog">Les objets du jeu.</param>
    /// <returns>Les trois plus joués à chaque place ; chaque part se calcule sur les parties qui ont atteint cette place.</returns>
    public static MatchupItemsDto Describe(IReadOnlyList<IItemGame> matches, IReadOnlyDictionary<int, CatalogItem> catalog)
    {
        int games = 0;
        List<(bool Win, List<CatalogItem> Items)> builds = new List<(bool Win, List<CatalogItem> Items)>();
        List<(bool Win, CatalogItem Item)> fourth = new List<(bool Win, CatalogItem Item)>();
        List<(bool Win, CatalogItem Item)> fifth = new List<(bool Win, CatalogItem Item)>();
        List<(bool Win, CatalogItem Item)> boots = new List<(bool Win, CatalogItem Item)>();
        List<(bool Win, CatalogItem Item)> starters = new List<(bool Win, CatalogItem Item)>();
        foreach (IItemGame match in matches)
        {
            // L'objet de départ est le premier achat de la partie, sans compter potions et balises.
            CatalogItem? starter = (match.PurchasedItems ?? new List<int>())
                .Where(catalog.ContainsKey)
                .Select(id => catalog[id])
                .FirstOrDefault(i => i.Category != ItemCategory.Consumable);
            if (starter is not null)
            {
                starters.Add((match.Win, starter));
            }

            // Un objet racheté après une vente garde sa première place.
            List<CatalogItem> items = (match.PurchasedItems ?? new List<int>()).Distinct().Where(catalog.ContainsKey).Select(id => catalog[id]).ToList();
            List<CatalogItem> finished = items.Where(i => i.Category == ItemCategory.Finished).ToList();

            // Les chaussures améliorées s'achètent après leur modèle de base : le premier achat donne ce modèle.
            CatalogItem? firstBoots = items.FirstOrDefault(i => i.Category == ItemCategory.Boots);
            games += finished.Count > 0 || firstBoots is not null ? 1 : 0;
            if (firstBoots is not null)
            {
                boots.Add((match.Win, firstBoots));
            }

            if (finished.Count >= BuildLength)
            {
                builds.Add((match.Win, finished.Take(BuildLength).ToList()));
            }

            if (finished.Count > BuildLength)
            {
                fourth.Add((match.Win, finished[BuildLength]));
            }

            if (finished.Count > BuildLength + 1)
            {
                fifth.Add((match.Win, finished[BuildLength + 1]));
            }
        }

        return new MatchupItemsDto
        {
            Games = games,
            Starters = TopPicks(starters),
            Builds = TopBuilds(builds),
            Fourth = TopPicks(fourth),
            Fifth = TopPicks(fifth),
            Boots = TopPicks(boots)
        };
    }

    private static List<ItemBuildDto> TopBuilds(List<(bool Win, List<CatalogItem> Items)> games)
    {
        return games
            .GroupBy(g => string.Join('>', g.Items.Select(i => i.Id)))
            .Select(group => new ItemBuildDto
            {
                Items = group.First().Items.Select(ToDto).ToList(),
                Games = group.Count(),
                PickRate = PlayedMatches.Percentage(group.Count(), games.Count),
                WinRate = PlayedMatches.WinRate(group.Count(g => g.Win), group.Count()),
                IsReliable = group.Count() >= ReliableGames
            })
            .OrderByDescending(p => p.Games)
            .ThenByDescending(p => p.WinRate)
            .Take(TopCount)
            .ToList();
    }

    private static List<ItemPickDto> TopPicks(List<(bool Win, CatalogItem Item)> games)
    {
        return games
            .GroupBy(g => g.Item.Id)
            .Select(group => new ItemPickDto
            {
                Item = ToDto(group.First().Item),
                Games = group.Count(),
                PickRate = PlayedMatches.Percentage(group.Count(), games.Count),
                WinRate = PlayedMatches.WinRate(group.Count(g => g.Win), group.Count()),
                IsReliable = group.Count() >= ReliableGames
            })
            .OrderByDescending(p => p.Games)
            .ThenByDescending(p => p.WinRate)
            .Take(TopCount)
            .ToList();
    }

    private static ItemDto ToDto(CatalogItem item) => new ItemDto { Id = item.Id, Name = item.Name, ImageUrl = item.ImageUrl };
}
