using RecallStats.Application.Dtos;
using RecallStats.Application.Items;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Tests.Items;

/// <summary>Tests de <see cref="MatchupItems"/>.</summary>
public class MatchupItemsTests
{
    private const int Doran = 1056;
    private const int Elixir = 2139;
    private const int Sorcerer = 3020;
    private const int SpellslingerUpgrade = 3175;
    private const int Rabadon = 3089;
    private const int Banshee = 3102;
    private const int Malignance = 3118;
    private const int VoidStaff = 3135;
    private const int Zhonya = 3157;
    private const int Shadowflame = 4645;
    private const int Removed = 999_999;

    private readonly List<PlayedMatch> _matches;

    /// <summary>Prépare un matchup sans partie.</summary>
    public MatchupItemsTests()
    {
        _matches = new List<PlayedMatch>();
    }

    /// <summary>Composants, objets inconnus et chaussures ne décalent pas l'ordre des objets terminés.</summary>
    [Fact]
    public async Task Describe_ShouldKeepOnlyFinishedItems_InPurchaseOrder()
    {
        Add(true, Doran, Malignance, Sorcerer, Removed, Shadowflame, Rabadon, Zhonya, VoidStaff, Banshee);

        MatchupItemsDto items = await DescribeAsync();

        Assert.Equal(new[] { Malignance, Shadowflame, Rabadon }, Assert.Single(items.Builds).Items.Select(i => i.Id));
        Assert.Equal(Zhonya, Assert.Single(items.Fourth).Item.Id);
        Assert.Equal(VoidStaff, Assert.Single(items.Fifth).Item.Id);
    }

    /// <summary>Chaque part se calcule sur les parties qui ont atteint cette place.</summary>
    [Fact]
    public async Task Describe_ShouldCountOnlyGamesThatReachedThePosition()
    {
        Add(true, Malignance, Shadowflame, Rabadon, Zhonya);
        Add(false, Malignance, Shadowflame, Rabadon);
        Add(false, Malignance, Shadowflame);

        MatchupItemsDto items = await DescribeAsync();

        Assert.Equal(3, items.Games);
        Assert.Equal((2, 100.0, 50.0), (items.Builds[0].Games, items.Builds[0].PickRate, items.Builds[0].WinRate));
        Assert.Equal((1, 100.0, 100.0), (items.Fourth[0].Games, items.Fourth[0].PickRate, items.Fourth[0].WinRate));
    }

    /// <summary>Un pourcentage de victoires n'est fiable qu'à partir de 10 parties.</summary>
    /// <param name="count">Le nombre de parties.</param>
    /// <param name="expected">Le résultat attendu.</param>
    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    public async Task Describe_ShouldTellWhetherWinRateIsReliable(int count, bool expected)
    {
        for (int i = 0; i < count; i++)
        {
            Add(true, Sorcerer, Malignance, Shadowflame, Rabadon);
        }

        MatchupItemsDto items = await DescribeAsync();

        Assert.Equal(expected, Assert.Single(items.Boots).IsReliable);
        Assert.Equal(expected, Assert.Single(items.Builds).IsReliable);
    }

    /// <summary>Des chaussures améliorées comptent comme leur modèle de base.</summary>
    [Fact]
    public async Task Describe_ShouldKeepBaseBoots_WhenTheyAreUpgraded()
    {
        Add(true, Sorcerer, Malignance, SpellslingerUpgrade);

        MatchupItemsDto items = await DescribeAsync();

        Assert.Equal(Sorcerer, Assert.Single(items.Boots).Item.Id);
    }

    /// <summary>Un objet vendu puis racheté n'occupe qu'une place.</summary>
    [Fact]
    public async Task Describe_ShouldCountItemOnce_WhenItIsBoughtTwice()
    {
        Add(true, Malignance, Shadowflame, Malignance, Rabadon);

        MatchupItemsDto items = await DescribeAsync();

        Assert.Equal(new[] { Malignance, Shadowflame, Rabadon }, Assert.Single(items.Builds).Items.Select(i => i.Id));
        Assert.Empty(items.Fourth);
    }

    /// <summary>L'objet de départ est le premier achat de la partie, potions et élixirs exclus.</summary>
    [Fact]
    public async Task Describe_ShouldTakeFirstNonConsumablePurchase_AsStarter()
    {
        Add(true, Elixir, Doran, Malignance, Shadowflame, Rabadon);
        Add(false, Doran, Malignance);

        MatchupItemsDto items = await DescribeAsync();

        ItemPickDto starter = Assert.Single(items.Starters);
        Assert.Equal((Doran, 2), (starter.Item.Id, starter.Games));
    }

    /// <summary>Une partie dont la chronologie n'est pas encore lue n'est pas comptée.</summary>
    [Fact]
    public async Task Describe_ShouldIgnoreMatch_WhenItemsAreNotReadYet()
    {
        _matches.Add(new PlayedMatch { Win = true });

        MatchupItemsDto items = await DescribeAsync();

        Assert.Equal(0, items.Games);
        Assert.Empty(items.Builds);
    }

    private void Add(bool win, params int[] items) => _matches.Add(new PlayedMatch { Win = win, PurchasedItems = items.ToList() });

    private async Task<MatchupItemsDto> DescribeAsync() => MatchupItems.Describe(_matches, await new FakeItemCatalog().GetAllAsync(CancellationToken.None));
}
