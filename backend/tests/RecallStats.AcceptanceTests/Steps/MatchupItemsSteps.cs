using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes des objets les plus joués sur un matchup (US-5.1).</summary>
[Binding]
public class MatchupItemsSteps
{
    /// <summary>Texte affiché quand aucune partie du matchup n'a d'objet connu.</summary>
    public const string NoItemsText = "Aucun objet connu sur ce matchup";

    private static readonly string[] _firstItems = new[] { "Malfaisance", "Flamme-ombre", "Coiffe de Rabadon" };

    private readonly ScenarioContextApi _context;
    private readonly MatchupPageSteps _pageSteps;
    private readonly List<ItemGame> _games;
    private bool _isPageOpen;

    /// <summary>Initialise les étapes avec l'état du scénario et l'ouverture de la page d'un matchup.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="pageSteps">Les étapes de la page d'un matchup.</param>
    public MatchupItemsSteps(ScenarioContextApi context, MatchupPageSteps pageSteps)
    {
        _context = context;
        _pageSteps = pageSteps;
        _games = new List<ItemGame>();
        _isPageOpen = false;
    }

    /// <summary>Joue des parties dont les trois premiers objets sont donnés ; une case vide arrête la partie avant.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Les parties.</param>
    [Given("{string} a joué {string} contre {string} en {string} avec ces premiers objets :")]
    public void GivenFirstItems(string riotId, string champion, string opponent, string role, DataTable table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            string[] items = new[] { row["1er objet"], row["2e objet"], row["3e objet"] }.Where(i => i.Length > 0).ToArray();
            Play(champion, opponent, role, row, items);
        }
    }

    /// <summary>Joue des parties qui ne diffèrent que par leur objet de départ.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Colonnes parties, victoires et objet de départ.</param>
    [Given("{string} a joué {string} contre {string} en {string} avec ces objets de départ :")]
    public void GivenStarters(string riotId, string champion, string opponent, string role, DataTable table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            Play(champion, opponent, role, row, new[] { row["objet de départ"], "Malfaisance", "Flamme-ombre", "Coiffe de Rabadon" });
        }
    }

    /// <summary>Joue des parties qui ne diffèrent que par leur quatrième objet.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Les parties.</param>
    [Given("{string} a joué {string} contre {string} en {string} avec ces quatrièmes objets :")]
    public void GivenFourthItems(string riotId, string champion, string opponent, string role, DataTable table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            Play(champion, opponent, role, row, _firstItems.Append(row["objet"]).ToArray());
        }
    }

    /// <summary>Joue des parties qui ne diffèrent que par leurs chaussures.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Les parties.</param>
    [Given("{string} a joué {string} contre {string} en {string} avec ces chaussures :")]
    public void GivenBoots(string riotId, string champion, string opponent, string role, DataTable table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            Play(champion, opponent, role, row, new[] { row["chaussures"] });
        }
    }

    /// <summary>Joue plusieurs fois un matchup avec les mêmes chaussures.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="count">Le nombre de parties.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="boots">Les chaussures.</param>
    [Given("{string} a joué {int} fois {string} contre {string} en {string} avec {string}")]
    public void GivenGamesWithBoots(string riotId, int count, string champion, string opponent, string role, string boots)
    {
        for (int i = 0; i < count; i++)
        {
            NewGame(champion, opponent, role, "Solo/Duo", true).Buy(boots);
        }
    }

    /// <summary>Joue des enchaînements différents ; le dernier ne l'est qu'une fois, les autres deux fois.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="count">Le nombre d'enchaînements.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a joué {int} enchaînements différents avec {string} contre {string} en {string}")]
    public void GivenDifferentBuilds(string riotId, int count, string champion, string opponent, string role)
    {
        string[] thirdItems = new[] { "Coiffe de Rabadon", "Sablier de Zhonya", "Voile de la banshee", "Bâton du vide" };
        for (int i = 0; i < count; i++)
        {
            for (int game = 0; game < (i == count - 1 ? 1 : 2); game++)
            {
                NewGame(champion, opponent, role, "Solo/Duo", true).Buy("Malfaisance", "Flamme-ombre", thirdItems[i]);
            }
        }
    }

    /// <summary>Joue des parties arrêtées au quatrième objet.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="count">Le nombre de parties.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a joué {int} parties avec {string} contre {string} en {string}")]
    public void GivenGames(string riotId, int count, string champion, string opponent, string role)
    {
        for (int i = 0; i < count; i++)
        {
            NewGame(champion, opponent, role, "Solo/Duo", false).Buy(_firstItems.Append("Sablier de Zhonya").ToArray());
        }
    }

    /// <summary>Prolonge certaines parties jusqu'au cinquième objet.</summary>
    /// <param name="count">Le nombre de parties prolongées.</param>
    /// <param name="item">Leur cinquième objet.</param>
    /// <param name="wins">Le nombre de victoires parmi elles.</param>
    [Given("{int} de ces parties ont atteint le 5e objet, toujours {string}, dont {int} victoires")]
    public void GivenFifthItem(int count, string item, int wins)
    {
        for (int i = 0; i < count; i++)
        {
            _games[i].Buy(item);
            _games[i].Win = i < wins;
        }
    }

    /// <summary>Joue une partie, dont les achats sont donnés ensuite.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a joué une partie avec {string} contre {string} en {string}")]
    public void GivenOneGame(string riotId, string champion, string opponent, string role) => NewGame(champion, opponent, role, "Solo/Duo", true);

    /// <summary>Joue une partie dans chaque file.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="first">Première file.</param>
    /// <param name="second">Deuxième file.</param>
    /// <param name="third">Troisième file.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a joué une partie {string}, une {string} et une {string} avec {string} contre {string} en {string}")]
    public void GivenOneGamePerQueue(string riotId, string first, string second, string third, string champion, string opponent, string role)
    {
        foreach (string queue in new[] { first, second, third })
        {
            NewGame(champion, opponent, role, queue, true).Buy(_firstItems);
        }
    }

    /// <summary>Achète trois objets dans la dernière partie.</summary>
    /// <param name="first">Premier achat.</param>
    /// <param name="second">Deuxième achat.</param>
    /// <param name="third">Troisième achat.</param>
    [Given("ses achats ont été, dans l'ordre, {string}, {string} et {string}")]
    [Given("ses achats ont ensuite été, dans l'ordre, {string}, {string} et {string}")]
    public void GivenThreePurchases(string first, string second, string third) => _games[^1].Buy(first, second, third);

    /// <summary>Achète quatre objets dans la dernière partie.</summary>
    /// <param name="first">Premier achat.</param>
    /// <param name="second">Deuxième achat.</param>
    /// <param name="third">Troisième achat.</param>
    /// <param name="fourth">Quatrième achat.</param>
    [Given("ses achats ont été, dans l'ordre, {string}, {string}, {string} et {string}")]
    public void GivenFourPurchases(string first, string second, string third, string fourth) => _games[^1].Buy(first, second, third, fourth);

    /// <summary>Achète cinq objets dans la dernière partie.</summary>
    /// <param name="first">Premier achat.</param>
    /// <param name="second">Deuxième achat.</param>
    /// <param name="third">Troisième achat.</param>
    /// <param name="fourth">Quatrième achat.</param>
    /// <param name="fifth">Cinquième achat.</param>
    [Given("ses achats ont été, dans l'ordre, {string}, {string}, {string}, {string} et {string}")]
    public void GivenFivePurchases(string first, string second, string third, string fourth, string fifth) => _games[^1].Buy(first, second, third, fourth, fifth);

    /// <summary>Achète un objet dans la dernière partie, puis annule.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="item">L'objet.</param>
    [Given("{string} a acheté {string} puis annulé cet achat")]
    public void GivenUndonePurchase(string riotId, string item)
    {
        _games[^1].Buy(item);
        _games[^1].Undo(item);
    }

    /// <summary>Une vente n'apparaît pas dans les événements lus par l'application : rien à préparer, l'achat seul compte.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="item">L'objet vendu.</param>
    [Given("{string} a vendu {string} en fin de partie")]
    public void GivenSoldItem(string riotId, string item) => Assert.Contains(_games[^1].Events, e => e.ItemId == FakeItemCatalog.IdOf(item) && !e.IsUndo);

    /// <summary>Joue trois fois un enchaînement, et une fois un autre, puis laisse l'application lire ces parties.</summary>
    /// <param name="build">L'enchaînement le plus joué.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} est mon enchaînement le plus joué avec {string} contre {string} en {string}")]
    public async Task GivenMostPlayedBuildAsync(string build, string champion, string opponent, string role)
    {
        NewGame(champion, opponent, role, "Solo/Duo", true).Buy("Morellonomicon", "Bâton du vide", "Voile de la banshee");
        for (int i = 0; i < 3; i++)
        {
            NewGame(champion, opponent, role, "Solo/Duo", false).Buy(build.Split(" > "));
        }

        await PublishAsync();
    }

    /// <summary>Ouvre la page d'un matchup, parties et objets lus.</summary>
    /// <param name="matchup">Le matchup, ex. « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    [When("j'ouvre le matchup {string} en {string}")]
    public async Task WhenIOpenMatchupAsync(string matchup, string role)
    {
        await PublishAsync();
        await _pageSteps.GivenPageIsOpenAsync(matchup, role);
        _isPageOpen = true;
    }

    /// <summary>Vérifie les enchaînements affichés, dans l'ordre, sans aucun autre.</summary>
    /// <param name="table">Les lignes attendues.</param>
    [Then("les enchaînements affichés sont :")]
    public void ThenBuildsAre(DataTable table)
    {
        IEnumerable<string> expected = table.Rows.Select(r => $"{r["enchaînement"]} | {r["parties"]} | {r["victoires"]}");

        Assert.Equal(expected, Displayed.Builds.Select(b => $"{Text(b)} | {RankParser.Percentage(b.PickRate)} | {RankParser.Percentage(b.WinRate)}"));
    }

    /// <summary>Vérifie le nombre d'enchaînements affichés.</summary>
    /// <param name="count">Le nombre attendu.</param>
    [Then("{int} enchaînements sont affichés")]
    public void ThenBuildCountIs(int count) => Assert.Equal(count, Displayed.Builds.Count);

    /// <summary>Vérifie que le dernier enchaînement préparé, joué une seule fois, est écarté.</summary>
    [Then("l'enchaînement le moins joué n'est pas affiché")]
    public void ThenLeastPlayedBuildIsHidden()
    {
        IEnumerable<int> leastPlayed = _games[^1].Events.Select(e => e.ItemId);

        Assert.DoesNotContain(Displayed.Builds, b => b.Items.Select(i => i.Id).SequenceEqual(leastPlayed));
    }

    /// <summary>Vérifie l'enchaînement affiché en premier.</summary>
    /// <param name="build">L'enchaînement attendu.</param>
    [Then("l'enchaînement affiché est {string}")]
    public void ThenFirstBuildIs(string build) => Assert.Equal(build, Text(Displayed.Builds[0]));

    /// <summary>Vérifie les objets de départ affichés, dans l'ordre.</summary>
    /// <param name="table">Colonnes objet, parties et victoires.</param>
    [Then("les objets de départ affichés sont :")]
    public void ThenStartersAre(DataTable table) => AssertPicks(table, Displayed.Starters);

    /// <summary>Vérifie l'objet de départ le plus joué.</summary>
    /// <param name="item">L'objet attendu.</param>
    [Then("l'objet de départ affiché est {string}")]
    public void ThenFirstStarterIs(string item) => Assert.Equal(item, Displayed.Starters[0].Item.Name);

    /// <summary>Vérifie le top 3 du quatrième ou du cinquième objet.</summary>
    /// <param name="position">La position, telle qu'à l'écran.</param>
    /// <param name="table">Les lignes attendues.</param>
    [Then("le top 3 du {string} est :")]
    public void ThenTopIs(string position, DataTable table)
    {
        List<ItemPickDto> picks = position switch
        {
            "4e objet" => Displayed.Fourth,
            "5e objet" => Displayed.Fifth,
            _ => throw new PendingStepException()
        };
        AssertPicks(table, picks);
    }

    /// <summary>Vérifie le top 3 des chaussures.</summary>
    /// <param name="table">Les lignes attendues.</param>
    [Then("le top 3 des chaussures est :")]
    public void ThenTopBootsAre(DataTable table) => AssertPicks(table, Displayed.Boots);

    /// <summary>Vérifie le nombre de parties affiché à côté des seules chaussures jouées.</summary>
    /// <param name="boots">Les chaussures.</param>
    /// <param name="games">Le texte attendu.</param>
    [Then("{string} est affiché avec {string}")]
    public void ThenBootsShowGames(string boots, string games)
    {
        ItemPickDto pick = Assert.Single(Displayed.Boots);

        Assert.Equal((boots, games), (pick.Item.Name, $"{pick.Games} parties"));
    }

    /// <summary>Vérifie si la carte des seules chaussures jouées est mise en avant, comme celles qui reposent sur assez de parties.</summary>
    /// <param name="display">« mise en avant » ou « normale ».</param>
    [Then("^sa carte est (mise en avant|normale)$")]
    public void ThenCardIs(string display) => Assert.Equal(display == "mise en avant", Assert.Single(Displayed.Boots).IsReliable);

    /// <summary>Vérifie le nombre de parties prises en compte.</summary>
    /// <param name="count">Le nombre attendu.</param>
    [Then(@"^les objets sont calculés sur (\d+) parties?$")]
    public void ThenGamesAre(int count) => Assert.Equal(count, Displayed.Games);

    private MatchupItemsDto Displayed
    {
        get
        {
            if (_context.TopItems is not null)
            {
                return _context.TopItems.Items;
            }

            MatchupDto? matchup = _isPageOpen ? _context.MatchupPage : _context.LastLive.Matchup;
            return matchup?.Items ?? throw new InvalidOperationException("Aucun matchup affiché.");
        }
    }

    private static void AssertPicks(DataTable table, List<ItemPickDto> picks)
    {
        IEnumerable<string> expected = table.Rows.Select(r => $"{r["objet"]} | {r["parties"]} | {r["victoires"]}");

        Assert.Equal(expected, picks.Select(p => $"{p.Item.Name} | {RankParser.Percentage(p.PickRate)} | {RankParser.Percentage(p.WinRate)}"));
    }

    private static string Text(ItemBuildDto build) => string.Join(" > ", build.Items.Select(i => i.Name));

    private void Play(string champion, string opponent, string role, DataTableRow row, string[] items)
    {
        for (int i = 0; i < int.Parse(row["parties"]); i++)
        {
            NewGame(champion, opponent, role, "Solo/Duo", i < int.Parse(row["victoires"])).Buy(items);
        }
    }

    private ItemGame NewGame(string champion, string opponent, string role, string queue, bool win)
    {
        ItemGame game = new ItemGame(champion, opponent, RankParser.Role(role), RankParser.MatchQueue(queue), win);
        _games.Add(game);
        return game;
    }

    /// <summary>Envoie à Riot les parties décrites par le scénario, puis les fait lire par l'API.</summary>
    /// <returns>Une tâche terminée quand les parties sont enregistrées.</returns>
    public async Task PublishAsync()
    {
        for (int i = 0; i < _games.Count; i++)
        {
            ItemGame game = _games[i];
            string matchId = _context.Riot.AddMatch(game.Queue, _context.Time.GetUtcNow().AddHours(-1 - i), game.Win, game.Champion, game.Opponent, game.Role);
            _context.Riot.SetItemEvents(matchId, game.Events);
        }

        // Les nouvelles parties ne sont redemandées à Riot qu'après un délai, et sur les deux dernières heures seulement une fois la saison lue.
        _context.Time.Advance(TimeSpan.FromMinutes(1));
        await _context.SyncMatchesAsync();
    }
}
