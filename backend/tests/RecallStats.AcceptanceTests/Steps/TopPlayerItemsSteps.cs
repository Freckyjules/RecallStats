using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes des objets des meilleurs joueurs (US-5.2), jouées sur l'API ; la tâche de fond est avancée à la main.</summary>
[Binding]
public class TopPlayerItemsSteps
{
    /// <summary>Texte affiché quand la recherche n'a encore rien donné.</summary>
    public const string NoGamesText = "Aucune partie des meilleurs joueurs sur ce matchup";

    /// <summary>Message affiché quand Riot ne répond plus pendant la recherche.</summary>
    public const string PausedMessage = "Recherche en pause, le service Riot ne répond pas";

    /// <summary>Nom du choix qui montre les objets de tous les joueurs Master et plus.</summary>
    public const string MasterSource = "Master +";

    private static readonly string[] _items = new[] { "Malfaisance", "Flamme-ombre", "Coiffe de Rabadon" };

    private readonly ScenarioContextApi _context;
    private readonly MatchupPageSteps _pageSteps;
    private readonly MatchupSteps _matchupSteps;
    private readonly List<string> _specialists;
    private string _player;
    private string _matchup;
    private string _role;
    private int _gameCount;

    /// <summary>Initialise les étapes avec l'état du scénario et l'ouverture des écrans.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="pageSteps">Les étapes de la page d'un matchup.</param>
    /// <param name="matchupSteps">Les étapes de la partie en cours.</param>
    public TopPlayerItemsSteps(ScenarioContextApi context, MatchupPageSteps pageSteps, MatchupSteps matchupSteps)
    {
        _context = context;
        _pageSteps = pageSteps;
        _matchupSteps = matchupSteps;
        _specialists = new List<string>();
        _player = string.Empty;
        _matchup = string.Empty;
        _role = "Mid";
        _gameCount = 0;
    }

    /// <summary>Vérifie que les faux patchs partent de celui du scénario.</summary>
    /// <param name="patch">Le patch.</param>
    [Given("le patch en cours est {string}")]
    public void GivenCurrentPatchIs(string patch) => Assert.Equal(patch, FakePatchCatalog.Patches[0]);

    /// <summary>Un appareil neuf n'a retenu aucun choix.</summary>
    [Given("je n'ai jamais choisi quels objets afficher")]
    public void GivenNoChoice() => Assert.False(_context.ShowsTopPlayers);

    /// <summary>Fait jouer un matchup par un spécialiste de chaque serveur, avec des objets donnés.</summary>
    /// <param name="champion">Le champion.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Les parties.</param>
    [Given("les spécialistes de {string} l'ont jouée contre {string} en {string} avec ces premiers objets :")]
    public void GivenSpecialistsPlayed(string champion, string opponent, string role, DataTable table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            for (int i = 0; i < int.Parse(row["parties"]); i++)
            {
                PlayAsSpecialist(champion, opponent, role, i < int.Parse(row["victoires"]), row["1er objet"], row["2e objet"], row["3e objet"]);
            }
        }
    }

    /// <summary>Fait jouer un matchup plusieurs fois par un spécialiste de chaque serveur.</summary>
    /// <param name="champion">Le champion.</param>
    /// <param name="count">Le nombre de parties.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [Given("les spécialistes de {string} l'ont jouée {int} fois contre {string} en {string}")]
    public void GivenSpecialistsPlayedTimes(string champion, int count, string opponent, string role)
    {
        for (int i = 0; i < count; i++)
        {
            PlayAsSpecialist(champion, opponent, role, true, _items);
        }
    }

    /// <summary>La page d'un matchup est ouverte.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("le matchup {string} en {string} est ouvert")]
    public async Task GivenMatchupIsOpenAsync(string matchup, string role)
    {
        _matchup = matchup;
        _role = role;
        await _pageSteps.GivenPageIsOpenAsync(matchup, role);
    }

    /// <summary>La partie en cours se joue sur un matchup.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("l'écran \"Partie en cours\" affiche le matchup {string} en {string}")]
    public async Task GivenLiveMatchupAsync(string matchup, string role)
    {
        _matchup = matchup;
        _role = role;
        await _matchupSteps.GivenMatchupIsAsync(matchup);
    }

    /// <summary>Choisit les meilleurs joueurs, et laisse la recherche aller au bout.</summary>
    [When(@"^je choisis ""(Spécialistes|Master \+)""$")]
    public async Task WhenIChooseTopPlayersAsync(string source)
    {
        _context.ShowsTopPlayers = true;
        _context.ShowsMasterPlayers = source == MasterSource;
        await SearchAllAsync();
    }

    /// <summary>Le choix a été fait sur un autre matchup.</summary>
    /// <param name="matchup">Le matchup.</param>
    [Given(@"^j'ai choisi ""(Spécialistes|Master \+)"" sur le matchup ""(.*)""$")]
    public async Task GivenIChoseTopPlayersAsync(string source, string matchup)
    {
        await GivenMatchupIsOpenAsync(matchup, "Mid");
        await WhenIChooseTopPlayersAsync(source);
    }

    /// <summary>Les objets des meilleurs joueurs sont affichés, la recherche vient de partir.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("les objets des meilleurs joueurs sont affichés sur {string} en {string}")]
    [When("je rouvre les objets des meilleurs joueurs sur {string} en {string}")]
    public async Task GivenTopItemsAreDisplayedAsync(string matchup, string role)
    {
        _context.ShowsTopPlayers = true;
        await GivenMatchupIsOpenAsync(matchup, role);
        await _context.SurveyTopPlayersAsync();
    }

    /// <summary>Une partie de la recherche est faite.</summary>
    /// <param name="count">Le nombre de parties trouvées.</param>
    [When("{int} de ces parties ont été trouvées")]
    public async Task WhenGamesAreFoundAsync(int count)
    {
        for (int step = 0; _context.TopItems?.Items.Games < count; step++)
        {
            // Un serveur après l'autre : les parties arrivent une par une.
            Assert.True(await _context.SearchTopMatchesOnceAsync(TopPlayerRules.Regions[step % 2]));
            await ReloadAsync();
        }
    }

    /// <summary>Une recherche a commencé, sans avoir trouvé toutes les parties.</summary>
    /// <param name="count">Le nombre de parties trouvées.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{int} parties des meilleurs joueurs ont été trouvées sur {string} en {string}")]
    public async Task GivenGamesWereFoundAsync(int count, string matchup, string role)
    {
        string[] champions = matchup.Split(" vs ");
        GivenSpecialistsPlayedTimes(champions[0], 12, champions[1], role);
        await GivenTopItemsAreDisplayedAsync(matchup, role);
        await WhenGamesAreFoundAsync(count);
    }

    /// <summary>L'écran est fermé, et l'API relancée : seul ce qui est enregistré reste.</summary>
    [Given("j'ai quitté le matchup avant la fin de la recherche")]
    public void GivenILeftTheMatchup() => _context.Restart();

    /// <summary>La recherche va au bout.</summary>
    [When("toutes les parties des spécialistes ont été lues")]
    [When("la recherche va au bout")]
    public async Task WhenAllGamesAreReadAsync() => await SearchAllAsync();

    /// <summary>Du temps passe, sans qu'aucun écran ne soit ouvert.</summary>
    /// <param name="days">Le nombre de jours.</param>
    [When("{int} jours passent")]
    public void WhenDaysPass(int days) => _context.Time.Advance(TimeSpan.FromDays(days));

    /// <summary>La tâche de fond va au bout, sans qu'aucun écran ne redemande le matchup.</summary>
    [When("la recherche va au bout sans moi")]
    public async Task WhenSearchEndsWithoutMeAsync()
    {
        foreach (string region in TopPlayerRules.Regions)
        {
            while (await _context.SearchTopMatchesOnceAsync(region))
            {
            }
        }
    }

    /// <summary>Rouvre le matchup et vérifie que tout est déjà là.</summary>
    /// <param name="count">Le nombre de parties attendu.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Then("les {int} parties sont déjà là quand je rouvre {string} en {string}")]
    public async Task ThenGamesAreReadyAsync(int count, string matchup, string role)
    {
        await GivenMatchupIsOpenAsync(matchup, role);

        Assert.Equal(count, _context.TopItems?.Items.Games);
    }

    /// <summary>Vérifie que la tâche de fond n'a plus rien à lire.</summary>
    [Then("la recherche de ce matchup est arrêtée")]
    public async Task ThenSearchIsStoppedAsync()
    {
        foreach (string region in TopPlayerRules.Regions)
        {
            Assert.False(await _context.SearchTopMatchesOnceAsync(region));
        }
    }

    /// <summary>Riot tombe en panne pendant la recherche.</summary>
    [When("le service Riot devient indisponible")]
    public async Task WhenRiotBecomesUnavailableAsync()
    {
        _context.TopPlayers.IsUnavailable = true;
        foreach (string region in TopPlayerRules.Regions)
        {
            Assert.False(await _context.SearchTopMatchesOnceAsync(region));
        }

        await ReloadAsync();
    }

    /// <summary>Déclare un joueur qui a un champion parmi ses préférés.</summary>
    /// <param name="rank">Son rang.</param>
    /// <param name="region">Son serveur.</param>
    /// <param name="champion">Le champion.</param>
    [Given("un joueur {string} du serveur {string} a {string} parmi ses 3 champions les plus joués")]
    public void GivenSpecialist(string rank, string region, string champion)
    {
        _player = _context.TopPlayers.AddPlayer(region, rank, "Garen", "Lux", champion);
    }

    /// <summary>Déclare un joueur qui n'a un champion qu'en quatrième.</summary>
    /// <param name="rank">Son rang.</param>
    /// <param name="region">Son serveur.</param>
    /// <param name="champion">Le champion.</param>
    [Given("un joueur {string} du serveur {string} n'a pas {string} parmi ses 3 champions les plus joués")]
    public void GivenNotSpecialist(string rank, string region, string champion)
    {
        _player = _context.TopPlayers.AddPlayer(region, rank, "Garen", "Lux", "Leona", champion);
    }

    /// <summary>Ce joueur joue une partie.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="champion">Le champion.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [When("il joue une partie {string} avec {string} contre {string} en {string}")]
    public void WhenThePlayerPlays(string queue, string champion, string opponent, string role)
    {
        Play(_player, champion, opponent, role, queue, FakePatchCatalog.Patches[0], true, _items);
        _matchup = $"{champion} vs {opponent}";
        _role = role;
    }

    /// <summary>Un spécialiste joue une partie dans une file.</summary>
    /// <param name="specialty">Son champion de prédilection.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="queue">La file.</param>
    [Given("un spécialiste de {string} a joué {string} contre {string} en {string} en file {string}")]
    public void GivenSpecialistPlayedInQueue(string specialty, string champion, string opponent, string role, string queue)
    {
        Play(_context.TopPlayers.AddPlayer("EUW", "Master", specialty), champion, opponent, role, queue, FakePatchCatalog.Patches[0], true, _items);
    }

    /// <summary>Un spécialiste joue une partie sur un patch.</summary>
    /// <param name="specialty">Son champion de prédilection.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="patch">Le patch.</param>
    [Given("un spécialiste de {string} a joué {string} contre {string} en {string} sur le patch {string}")]
    public void GivenSpecialistPlayedOnPatch(string specialty, string champion, string opponent, string role, string patch)
    {
        Play(_context.TopPlayers.AddPlayer("KR", "Master", specialty), champion, opponent, role, "Solo/Duo", patch, true, _items);
    }

    /// <summary>Ouvre les objets des meilleurs joueurs et laisse la recherche aller au bout.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [When("j'ouvre les objets des meilleurs joueurs sur {string} en {string}")]
    public async Task WhenIOpenTopItemsAsync(string matchup, string role)
    {
        await GivenTopItemsAreDisplayedAsync(matchup, role);
        await SearchAllAsync();
    }

    /// <summary>Vérifie à qui sont les objets affichés.</summary>
    /// <param name="source">« Mes objets », « Spécialistes » ou « Master + ».</param>
    [Then("les objets affichés sont ceux de {string}")]
    public void ThenItemsAreFrom(string source)
    {
        Assert.Equal(source != "Mes objets", _context.TopItems is not null);
        Assert.Equal(source == MasterSource, _context.ShowsTopPlayers && _context.ShowsMasterPlayers);
    }

    /// <summary>Vérifie que les objets affichés sont ceux des meilleurs joueurs contre un adversaire.</summary>
    /// <param name="opponent">L'adversaire.</param>
    [Then("les objets affichés sont ceux de \"Spécialistes\" contre {string}")]
    public void ThenItemsAreFromTopPlayersAgainst(string opponent)
    {
        Assert.NotNull(_context.TopItems);
        Assert.Equal(opponent, _context.LastLive.Matchup?.Opponent.Name);
    }

    /// <summary>Vérifie le compteur de parties, écrit comme à l'écran.</summary>
    /// <param name="text">Le texte attendu.</param>
    [Then("le compteur {string} est affiché")]
    public void ThenCounterIs(string text)
    {
        TopPlayerItemsDto items = Assert.IsType<TopPlayerItemsDto>(_context.TopItems);

        Assert.Equal(text, $"{items.Items.Games} parties trouvées{(items.IsSearching ? ", recherche en cours" : string.Empty)}");
    }

    /// <summary>Vérifie le nombre de parties affichées sans attendre la recherche.</summary>
    /// <param name="count">Le nombre attendu.</param>
    [Then("les objets sont aussitôt calculés sur {int} parties")]
    [Then("les objets restent calculés sur {int} parties")]
    public void ThenGamesAre(int count) => Assert.Equal(count, _context.TopItems?.Items.Games);

    /// <summary>Vérifie que la recherche reprend là où elle en était.</summary>
    [Then("la recherche continue")]
    public async Task ThenSearchContinuesAsync()
    {
        Assert.True(_context.TopItems?.IsSearching);

        await SearchAllAsync();

        Assert.Equal(_gameCount, _context.TopItems?.Items.Games);
    }

    /// <summary>Vérifie si la seule partie du scénario est prise en compte.</summary>
    /// <param name="result">« compte » ou « ne compte pas ».</param>
    [Then(@"^cette partie (compte|ne compte pas) dans les objets des meilleurs joueurs$")]
    public async Task ThenGameCountsAsync(string result)
    {
        await WhenIOpenTopItemsAsync(_matchup.Length > 0 ? _matchup : "Ahri vs Zed", _role);

        Assert.Equal(result == "compte" ? 1 : 0, _context.TopItems?.Items.Games);
    }

    /// <summary>Vérifie si la seule partie du scénario compte pour l'un des deux choix.</summary>
    /// <param name="result">« compte » ou « ne compte pas ».</param>
    /// <param name="source">« Spécialistes » ou « Master + ».</param>
    [Then(@"^(?:cette partie|elle) (compte|ne compte pas) dans les objets ""(Spécialistes|Master \+)""$")]
    public async Task ThenGameCountsForAsync(string result, string source)
    {
        int games = await CountGamesAsync(_matchup, _role, source);

        Assert.Equal(result == "compte" ? 1 : 0, games);
    }

    /// <summary>Fait jouer une partie entre deux joueurs, chacun dans la liste de l'autre.</summary>
    /// <param name="rank">Rang du premier joueur.</param>
    /// <param name="champion">Son champion.</param>
    /// <param name="opponentRank">Rang du joueur d'en face.</param>
    /// <param name="opponent">Son champion.</param>
    /// <param name="role">Le rôle des deux joueurs.</param>
    [Given("un joueur {string} joue {string} contre un joueur {string} qui joue {string}, en {string}")]
    public void GivenTwoPlayersFace(string rank, string champion, string opponentRank, string opponent, string role)
    {
        string player = _context.TopPlayers.AddPlayer("EUW", rank, "Garen");
        string other = _context.TopPlayers.AddPlayer("EUW", opponentRank, "Garen");
        _gameCount++;
        string matchId = $"DUEL_{_gameCount}";
        DateTimeOffset end = _context.Time.GetUtcNow().AddHours(-_gameCount);
        ItemGame game = new ItemGame(champion, opponent, RankParser.Role(role), MatchQueue.SoloDuo, true);
        game.Buy(_items);
        ItemGame opposite = new ItemGame(opponent, champion, RankParser.Role(role), MatchQueue.SoloDuo, false);
        opposite.Buy(_items);
        _context.TopPlayers.Play(player, game, FakePatchCatalog.Patches[0], end, matchId);
        _context.TopPlayers.Play(other, opposite, FakePatchCatalog.Patches[0], end, matchId);
    }

    /// <summary>Fait jouer une partie à un joueur qui n'est spécialiste d'aucun des deux champions.</summary>
    /// <param name="rank">Rang du joueur.</param>
    /// <param name="champion">Son champion.</param>
    /// <param name="opponent">Le champion d'en face.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="queue">La file.</param>
    /// <param name="patch">Le patch.</param>
    [Given("un joueur {string} a joué {string} contre {string} en {string} en file {string} sur le patch {string}")]
    public void GivenPlayerPlayedOnPatch(string rank, string champion, string opponent, string role, string queue, string patch)
    {
        Play(_context.TopPlayers.AddPlayer("EUW", rank, "Garen"), champion, opponent, role, queue, patch, true, _items);
    }

    /// <summary>Fait jouer une partie à chacun de plusieurs joueurs, aucun spécialiste du champion.</summary>
    /// <param name="count">Nombre de joueurs.</param>
    /// <param name="rank">Leur rang.</param>
    /// <param name="champion">Leur champion.</param>
    /// <param name="opponent">Le champion d'en face.</param>
    /// <param name="role">Le rôle.</param>
    [Given(@"^(\d+) joueurs ""(.*)"" ont joué ""(.*)"" contre ""(.*)"" en ""(.*)""$")]
    public void GivenPlayersPlayed(int count, string rank, string champion, string opponent, string role)
    {
        for (int i = 0; i < count; i++)
        {
            Play(_context.TopPlayers.AddPlayer("EUW", rank, "Garen"), champion, opponent, role, "Solo/Duo", FakePatchCatalog.Patches[0], true, _items);
        }
    }

    /// <summary>Ouvre un matchup avec le choix « Master + » ; le classement est déjà lu.</summary>
    /// <param name="matchup">Le matchup, « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    [Given("les objets \"Master +\" sont affichés sur {string} en {string}")]
    public async Task GivenMasterItemsAreDisplayedAsync(string matchup, string role)
    {
        _context.ShowsMasterPlayers = true;
        await GivenTopItemsAreDisplayedAsync(matchup, role);
    }

    /// <summary>Lit les parties Master et plus jusqu'à ce qu'un joueur de plus soit lu en entier, puis les objets des parties trouvées.</summary>
    [When("les parties d'un de ces joueurs ont été lues")]
    public async Task WhenOnePlayerIsReadAsync()
    {
        while (_context.TopItems?.MasterProgress is null or 0)
        {
            Assert.True(await _context.SweepMasterMatchesOnceAsync("EUW"));
            await ReloadAsync();
        }

        while (await _context.SearchTopMatchesOnceAsync("EUW"))
        {
        }

        await ReloadAsync();
    }

    /// <summary>Lit toutes les parties Master et plus, puis les objets des matchups demandés.</summary>
    [When("la lecture des parties Master + va au bout")]
    public async Task WhenMasterReadingEndsAsync()
    {
        _context.ShowsTopPlayers = true;
        _context.ShowsMasterPlayers = true;
        await SearchAllAsync();
    }

    /// <summary>Vérifie le nombre de parties d'un matchup avec l'un des deux choix.</summary>
    /// <param name="matchup">Le matchup, « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="count">Le nombre attendu.</param>
    /// <param name="source">« Spécialistes » ou « Master + ».</param>
    [Then(@"^""(.*)"" en ""(.*)"" compte (\d+) parties? dans les objets ""(Spécialistes|Master \+)""$")]
    public async Task ThenMatchupCountsAsync(string matchup, string role, int count, string source)
    {
        int games = await CountGamesAsync(matchup, role, source);

        Assert.Equal(count, games);
    }

    /// <summary>Vérifie le texte de l'avancement de la lecture « Master + ».</summary>
    /// <param name="text">Le texte attendu.</param>
    [Then("l'avancement {string} est affiché")]
    public void ThenProgressIs(string text)
    {
        TopPlayerItemsDto items = Assert.IsType<TopPlayerItemsDto>(_context.TopItems);
        Assert.Equal(text, $"Lecture des parties Master + : {items.MasterProgress} %");
    }

    /// <summary>Vérifie que la lecture « Master + » est finie.</summary>
    [Then("aucun avancement n'est affiché")]
    public void ThenNoProgress()
    {
        TopPlayerItemsDto items = Assert.IsType<TopPlayerItemsDto>(_context.TopItems);
        Assert.Null(items.MasterProgress);
    }

    // Ouvre le matchup avec le choix voulu, laisse les lectures aller au bout et compte les parties.
    private async Task<int> CountGamesAsync(string matchup, string role, string source)
    {
        _context.ShowsTopPlayers = true;
        _context.ShowsMasterPlayers = source == MasterSource;
        _matchup = matchup;
        _role = role;
        await ReloadAsync();
        await SearchAllAsync();
        return _context.TopItems?.Items.Games ?? 0;
    }

    private void PlayAsSpecialist(string champion, string opponent, string role, bool win, params string[] items)
    {
        if (_specialists.Count == 0)
        {
            _specialists.Add(_context.TopPlayers.AddPlayer("EUW", "Challenger", champion));
            _specialists.Add(_context.TopPlayers.AddPlayer("KR", "Master", "Garen", champion));
        }

        Play(_specialists[_gameCount % 2], champion, opponent, role, "Solo/Duo", FakePatchCatalog.Patches[0], win, items);
    }

    private void Play(string puuid, string champion, string opponent, string role, string queue, string patch, bool win, params string[] items)
    {
        _gameCount++;
        ItemGame game = new ItemGame(champion, opponent, RankParser.Role(role), RankParser.MatchQueue(queue), win);
        game.Buy(items);
        _context.TopPlayers.Play(puuid, game, patch, _context.Time.GetUtcNow().AddHours(-_gameCount));
    }

    private async Task SearchAllAsync()
    {
        await _context.SurveyTopPlayersAsync();
        await ReloadAsync();
        foreach (string region in TopPlayerRules.Regions)
        {
            while (await _context.SweepMasterMatchesOnceAsync(region))
            {
            }

            while (await _context.SearchTopMatchesOnceAsync(region))
            {
            }
        }

        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        // Aucun matchup ouvert : les lectures de fond avancent sans écran.
        if (_matchup.Length == 0)
        {
            return;
        }

        string[] champions = _matchup.Split(" vs ");
        await _context.LoadTopItemsAsync(champions[0], champions[1], RankParser.Role(_role));
    }
}
