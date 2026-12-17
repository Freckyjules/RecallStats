using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes du débrief de partie (EPIC-06), jouées sur l'API.</summary>
/// <remarks>Le débrief s'ouvre sur la partie annoncée à la fin du jeu, comme dans l'application.</remarks>
[Binding]
public class DebriefSteps
{
    private const string DebriefsUrl = "/api/debriefs";
    private const string RiotId = "Zephyr#EUW";

    private readonly ScenarioContextApi _context;
    private readonly DebriefState _state;
    private readonly MatchupNoteSteps _noteSteps;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="state">Les débriefs du scénario, injectés par Reqnroll.</param>
    /// <param name="noteSteps">Les étapes des notes, pour jouer une partie jusqu'à sa fin.</param>
    public DebriefSteps(ScenarioContextApi context, DebriefState state, MatchupNoteSteps noteSteps)
    {
        _context = context;
        _state = state;
        _noteSteps = noteSteps;
    }

    /// <summary>Une partie vient de se terminer, et son débrief n'a été ni enregistré ni ignoré.</summary>
    /// <param name="matchup">Le matchup, ex. « Mordekaiser contre Teemo ».</param>
    [Given("le débrief de la partie {string} n'est ni enregistré ni ignoré")]
    public async Task GivenDebriefIsWaitingAsync(string matchup)
    {
        string[] champions = matchup.Split(" contre ");
        await _noteSteps.GivenGameJustEndedAsync(RiotId, "Solo/Duo", champions[0], champions[1], "Top");
    }

    /// <summary>Une partie vient de se terminer, avec son détail et les LP gagnés ou perdus.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="table">Une ligne : file, champion, adversaire, rôle, résultat, durée, score, CS, CS adversaire, LP.</param>
    [Given("{string} vient de terminer la partie suivante :")]
    public async Task GivenGameJustEndedWithDetailsAsync(string riotId, Table table)
    {
        DataTableRow row = table.Rows[0];
        LaneRole role = RankParser.Role(row["rôle"]);
        RankedQueue queue = RankParser.Queue(row["file"]);
        bool win = row["résultat"] == "Victoire";
        int leaguePoints = int.Parse(row["LP"]);

        // Le rang est relevé juste avant et juste après la partie : c'est ce qui donne les LP gagnés.
        _context.Riot.SetRank(queue, "GOLD", "II", 40);
        await _context.SurveyRanksAsync();

        _context.Live.Game = LiveGames.Start(riotId, row["file"], row["champion"], role);
        LiveGames.AddEnemies(_context.Live.Game);
        LiveGames.SetEnemy(_context.Live.Game, row["adversaire"], role);
        await _context.LoadLiveAsync();
        _context.Live.Game = null;
        _context.Time.Advance(TimeSpan.FromMinutes(30));

        int[] score = row["score"].Split(" / ").Select(int.Parse).ToArray();
        string matchId = _context.Riot.PlayGame(queue, _context.Time.GetUtcNow().AddMinutes(-1), win, row["champion"], row["adversaire"], role);
        _context.Riot.SetDetails(matchId, new MatchDetails
        {
            Kills = score[0],
            Deaths = score[1],
            Assists = score[2],
            CreepScore = int.Parse(row["CS"]),
            DurationSeconds = int.Parse(row["durée"].Replace(" min", string.Empty)) * 60,
            Opponent = new OpponentDetails { CreepScore = int.Parse(row["CS adversaire"]) }
        });
        _context.Riot.SetRank(queue, "GOLD", "II", 40 + leaguePoints);
        await _context.SurveyRanksAsync();
        await _context.SyncMatchesAsync();
        await _context.LoadLiveAsync();
    }

    /// <summary>Le débrief n'a rien à proposer : Riot ne donne pas le déroulé de la partie.</summary>
    [Given("le débrief ne propose aucune note")]
    public void GivenDebriefProposesNothing()
    {
        // Le faux Riot ne publie aucun déroulé tant qu'un scénario ne le demande pas.
    }

    /// <summary>Pendant une phase de lane, le joueur a tué son adversaire et est mort contre lui, puis finit la phase avec un écart de CS.</summary>
    /// <param name="phase">La phase, telle qu'à l'écran.</param>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="opponent">Son adversaire.</param>
    /// <param name="kills">Kills sur l'adversaire.</param>
    /// <param name="deaths">Morts contre lui.</param>
    /// <param name="gap">Écart de CS en fin de phase.</param>
    [Given("pendant {string}, {string} a tué {string} {int} fois, est mort contre lui {int} fois et finit avec {int} CS d'écart")]
    public void GivenPhaseDuel(string phase, string riotId, string opponent, int kills, int deaths, int gap)
    {
        (int from, int to) = PhaseMinutes(phase);
        LaneDuelDto duel = LaneDuelBuilder.Lane(30, to, gap);
        LaneDuelBuilder.AddKills(duel, from * 60 + 20, kills, true, false);
        LaneDuelBuilder.AddKills(duel, from * 60 + 40, deaths, false, false);
        _context.Riot.LaneDuel = duel;
    }

    /// <summary>Le joueur a un écart de CS avec son adversaire à 15 minutes.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="gap">L'écart.</param>
    /// <param name="opponent">L'adversaire.</param>
    [Given("{string} a {int} CS d'écart avec {string} à 15 min")]
    public void GivenGapAtFifteen(string riotId, int gap, string opponent) => _context.Riot.LaneDuel = LaneDuelBuilder.Lane(30, 15, gap);

    /// <summary>Le joueur et son adversaire se sont tués en un contre un.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="kills">Kills sur l'adversaire.</param>
    /// <param name="deaths">Morts contre lui.</param>
    [Given("{string} a tué {string} {int} fois et est mort contre lui {int} fois, sans aide d'un côté comme de l'autre")]
    public void GivenSoloDuels(string riotId, string opponent, int kills, int deaths)
    {
        LaneDuelDto duel = LaneDuelBuilder.Lane(30, 15, 0);
        LaneDuelBuilder.AddKills(duel, 20 * 60, kills, true, true);
        LaneDuelBuilder.AddKills(duel, 22 * 60, deaths, false, true);
        _context.Riot.LaneDuel = duel;
    }

    /// <summary>Le joueur a participé à une part des kills de son équipe.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="share">La part, en pourcentage.</param>
    [Given("{string} a participé à {int} % des kills de son équipe")]
    public void GivenKillParticipation(string riotId, int share)
    {
        _context.Riot.NextDetails = new MatchDetails { KillParticipation = share, DurationSeconds = 27 * 60 };
        _context.Riot.LaneDuel = LaneDuelBuilder.Lane(27, 15, 0);
    }

    /// <summary>La partie a duré un nombre de minutes donné.</summary>
    /// <param name="minutes">La durée.</param>
    [Given("la partie s'est terminée à {int} min")]
    [Given("la partie a duré {int} min")]
    public void GivenGameLasted(int minutes)
    {
        _context.Riot.NextDetails = new MatchDetails { DurationSeconds = minutes * 60 };
        _context.Riot.LaneDuel = LaneDuelBuilder.Lane(minutes, 15, 0);
    }

    /// <summary>Après 30 minutes, le joueur a tué son adversaire sans mourir contre lui.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="kills">Kills sur l'adversaire.</param>
    [Given("après 30 min, {string} a tué {string} {int} fois sans mourir contre lui")]
    public void GivenLateKills(string riotId, string opponent, int kills)
    {
        LaneDuelDto duel = _context.Riot.LaneDuel ?? LaneDuelBuilder.Lane(36, 15, 0);
        LaneDuelBuilder.AddKills(duel, 31 * 60, kills, true, false);
        _context.Riot.LaneDuel = duel;
    }

    /// <summary>Riot donne un déroulé où un critère reçoit une note proposée.</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="rating">La note proposée.</param>
    [Given("{string} propose {int}")]
    public async Task GivenCriterionProposesAsync(string criterion, int rating)
    {
        if (criterion != "Engagements" || rating != 4)
        {
            throw new PendingStepException();
        }

        GivenSoloDuels(RiotId, "Zed", 2, 1);
        await WhenDebriefIsDisplayedAsync();
        ThenCriterionProposes(criterion, rating);
    }

    /// <summary>Riot ne répond plus.</summary>
    [Given("le service Riot ne répond pas")]
    public void GivenRiotIsDown() => _context.Riot.IsUnavailable = true;

    /// <summary>Des parties du matchup ont été jouées et débriefées, une par ligne.</summary>
    /// <param name="matchup">Le matchup, ex. « Mordekaiser vs Teemo ».</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Colonnes date et résultat, puis au choix score, point clé et une colonne par critère noté.</param>
    [Given("les débriefs suivants sont enregistrés pour le matchup {string} en {string} :")]
    public async Task GivenDebriefsExistAsync(string matchup, string role, Table table)
    {
        string[] champions = matchup.Split(" vs ");
        foreach (DataTableRow row in table.Rows)
        {
            _context.AdvanceTo(new DateTimeOffset(RankParser.Date(row["date"]).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero));
            if (table.ContainsColumn("score"))
            {
                int[] score = row["score"].Split(" / ").Select(int.Parse).ToArray();
                _context.Riot.NextDetails = new MatchDetails { Kills = score[0], Deaths = score[1], Assists = score[2], DurationSeconds = 30 * 60 };
            }

            string matchId = _context.Riot.AddMatch(MatchQueue.SoloDuo, _context.Time.GetUtcNow().AddMinutes(-2), row["résultat"] == "Victoire", champions[0], champions[1], RankParser.Role(role));
            await _context.SyncMatchesAsync();

            SaveDebriefRequestDto request = new SaveDebriefRequestDto { MatchId = matchId, KeyPoint = table.ContainsColumn("point clé") ? row["point clé"] : null };
            foreach (DebriefCriterionDto criterion in DebriefCriteria.Describe().Where(c => table.ContainsColumn(c.Label)))
            {
                string value = row[criterion.Label];
                RatingKeys.Set(request.Ratings, criterion.Key, value == "Non noté" ? null : int.Parse(value));
            }

            HttpResponseMessage response = await _context.Client.PostAsJsonAsync(DebriefsUrl, request, ScenarioContextApi.JsonOptions);
            response.EnsureSuccessStatusCode();
        }
    }

    /// <summary>Aucune partie du matchup n'a encore été débriefée.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("aucun débrief n'est enregistré pour le matchup {string} en {string}")]
    public void GivenNoDebrief(string matchup, string role)
    {
        // Chaque scénario part d'une base vide : il suffit de ne rien débriefer.
    }

    /// <summary>Ouvre une page de l'application : la fin de partie est relue.</summary>
    /// <param name="page">La page.</param>
    [When("j'ouvre la page {string}")]
    public async Task WhenIOpenPageAsync(string page) => await _context.LoadLiveAsync();

    /// <summary>Ouvre le débrief de la partie qui vient de se terminer.</summary>
    /// <remarks>Sans partie terminée dans le scénario, une partie Mordekaiser contre Teemo en Top vient de se terminer.</remarks>
    [When("le débrief s'affiche")]
    public async Task WhenDebriefIsDisplayedAsync()
    {
        if (!HasEndedGame())
        {
            await GivenDebriefIsWaitingAsync("Mordekaiser contre Teemo");
        }

        await DisplayAsync(Ended().MatchId);
    }

    /// <summary>Une nouvelle partie du matchup se termine, et son débrief s'ouvre.</summary>
    /// <param name="matchup">Le matchup, ex. « Mordekaiser contre Teemo ».</param>
    /// <param name="role">Le rôle.</param>
    [When("le débrief de la partie {string} en {string} s'affiche")]
    public async Task WhenMatchupDebriefIsDisplayedAsync(string matchup, string role)
    {
        string[] champions = matchup.Split(" contre ");
        await _noteSteps.GivenGameJustEndedAsync(RiotId, "Solo/Duo", champions[0], champions[1], role);
        await DisplayAsync(Ended().MatchId);
    }

    /// <summary>Écrit le point clé puis enregistre le débrief.</summary>
    /// <param name="keyPoint">Le point clé.</param>
    [When("j'écris le point clé {string} et que j'enregistre le débrief")]
    public async Task WhenIWriteKeyPointAsync(string keyPoint)
    {
        _state.Draft.KeyPoint = keyPoint;
        await SaveAsync();
    }

    /// <summary>Enregistre le débrief tel qu'il est : les notes proposées et non touchées partent avec lui.</summary>
    [When("j'enregistre le débrief")]
    public async Task WhenISaveDebriefAsync() => await SaveAsync();

    /// <summary>Enregistre un débrief sans rien y mettre.</summary>
    [When("j'enregistre le débrief sans noter de critère ni écrire de point clé")]
    public async Task WhenISaveEmptyDebriefAsync() => await SaveAsync();

    /// <summary>Note un critère, puis enregistre le débrief.</summary>
    /// <param name="criterion">Le critère, tel qu'à l'écran.</param>
    /// <param name="rating">La note, de 0 à 5.</param>
    [When("je note {string} à {int} et que j'enregistre le débrief")]
    public async Task WhenIRateAndSaveAsync(string criterion, int rating)
    {
        Rate(criterion, rating);
        await SaveAsync();
    }

    /// <summary>Le débrief est ouvert et un critère y est déjà noté.</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="rating">La note.</param>
    [Given("le débrief note {string} à {int}")]
    public async Task GivenDebriefRatesAsync(string criterion, int rating)
    {
        await WhenDebriefIsDisplayedAsync();
        Rate(criterion, rating);
    }

    /// <summary>Efface la note d'un critère, qui redevient non noté.</summary>
    /// <param name="criterion">Le critère.</param>
    [When("j'efface la note de {string}")]
    public void WhenIClearRating(string criterion) => Rate(criterion, null);

    /// <summary>Vérifie la valeur affichée pour un critère : la note choisie, ou « Non noté ».</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="shown">Le texte attendu, ex. « Non noté ».</param>
    [Then("{string} affiche {string}")]
    public void ThenCriterionShows(string criterion, string shown)
    {
        Assert.Equal(shown, Shown(criterion));
    }

    /// <summary>Vérifie la valeur affichée pour un critère et la raison écrite à côté.</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="shown">Le texte attendu, ex. « Non noté ».</param>
    /// <param name="reason">La raison attendue.</param>
    [Then("{string} affiche {string} avec la raison {string}")]
    public void ThenCriterionShowsWithReason(string criterion, string shown, string reason)
    {
        Assert.Equal(shown, Shown(criterion));
        Assert.Equal(reason, Criterion(criterion).Reason);
    }

    /// <summary>Vérifie la note proposée d'un critère.</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="rating">La note attendue.</param>
    [Then("{string} propose {int}")]
    public void ThenCriterionProposes(string criterion, int rating) => Assert.Equal(rating, Criterion(criterion).Suggestion);

    /// <summary>Vérifie la note proposée d'un critère et sa raison.</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="rating">La note attendue.</param>
    /// <param name="reason">La raison attendue.</param>
    [Then("{string} propose {int} avec la raison {string}")]
    public void ThenCriterionProposesWithReason(string criterion, int rating, string reason)
    {
        Assert.Equal(rating, Criterion(criterion).Suggestion);
        Assert.Equal(reason, Criterion(criterion).Reason);
    }

    /// <summary>Vérifie qu'aucune note n'est proposée.</summary>
    [Then("aucun critère n'est proposé")]
    public void ThenNothingIsProposed() => Assert.All(_state.Displayed!.Criteria, c => Assert.Null(c.Suggestion));

    /// <summary>Vérifie que le débrief s'enregistre quand même, noté à la main.</summary>
    [Then("je peux noter les critères et enregistrer le débrief")]
    public async Task ThenICanRateAndSaveAsync()
    {
        _context.Riot.IsUnavailable = false;
        Rate("Engagements", 3);
        await SaveAsync();
        Assert.True(_context.LastResponse.IsSuccessStatusCode);
    }

    /// <summary>Vérifie les critères de l'évaluation, groupe par groupe, dans l'ordre de l'écran.</summary>
    /// <param name="table">Colonnes groupe et critère.</param>
    [Then("l'évaluation propose les critères suivants, dans cet ordre :")]
    public void ThenCriteriaAre(Table table)
    {
        List<DebriefCriterionDto> criteria = _state.Displayed!.Criteria;
        Assert.Equal(table.Rows.Select(r => $"{r["groupe"]} · {r["critère"]}"), criteria.Select(c => $"{c.Group} · {c.Label}"));
    }

    /// <summary>Vérifie la note enregistrée d'un critère, sur la dernière partie du matchup.</summary>
    /// <param name="matchup">Le matchup, ex. « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="criterion">Le critère.</param>
    /// <param name="rating">La note attendue.</param>
    [Then("le débrief enregistré pour le matchup {string} en {string} note {string} à {int}")]
    public async Task ThenSavedRatingIsAsync(string matchup, string role, string criterion, int rating)
    {
        DebriefRatingsDto saved = await SavedRatingsAsync(matchup, role);
        Assert.Equal(rating, RatingKeys.Get(saved, Key(criterion)));
    }

    /// <summary>Vérifie qu'un critère est enregistré sans note.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="criterion">Le critère.</param>
    [Then("le débrief enregistré pour le matchup {string} en {string} laisse {string} non noté")]
    public async Task ThenSavedRatingIsEmptyAsync(string matchup, string role, string criterion)
    {
        DebriefRatingsDto saved = await SavedRatingsAsync(matchup, role);
        Assert.Null(RatingKeys.Get(saved, Key(criterion)));
    }

    /// <summary>Vérifie l'entête de l'historique du matchup, écrit comme à l'écran.</summary>
    /// <param name="text">Le texte attendu, ex. « 3 débriefs · 2 victoires · 1 défaite ».</param>
    [Then("l'historique du matchup affiche {string}")]
    public void ThenHistoryShows(string text)
    {
        DebriefHistoryDto history = History();
        string shown = history.Count == 0
            ? "Premier débrief sur ce matchup"
            : $"{Count(history.Count, "débrief")} · {Count(history.Wins, "victoire")} · {Count(history.Losses, "défaite")}";
        Assert.Equal(text, shown);
    }

    /// <summary>Vérifie la moyenne d'un critère dans l'historique, écrite comme à l'écran.</summary>
    /// <param name="criterion">Le critère.</param>
    /// <param name="average">La moyenne attendue, ex. « 3,0 », ou « -- » sans note.</param>
    [Then("l'historique du matchup affiche {string} à {string}")]
    public void ThenHistoryAverageIs(string criterion, string average)
    {
        double? value = History().Averages.Single(a => a.Label == criterion).Average;
        Assert.Equal(average, value is double v ? v.ToString("0.0", System.Globalization.CultureInfo.GetCultureInfo("fr-FR")) : "--");
    }

    /// <summary>Vérifie les débriefs précédents, écrits comme à l'écran, dans l'ordre.</summary>
    /// <param name="table">Colonnes en-tête, point clé et plaisir de jeu.</param>
    [Then("les débriefs précédents sont, dans cet ordre :")]
    public void ThenPreviousDebriefsAre(Table table)
    {
        List<PreviousDebriefDto> previous = _state.Displayed!.Previous;
        Assert.Equal(table.Rows.Select(r => r["en-tête"]), previous.Select(Heading));
        Assert.Equal(table.Rows.Select(r => r["point clé"]), previous.Select(p => p.KeyPoint));
        Assert.Equal(table.Rows.Select(r => r["plaisir de jeu"]), previous.Select(p => p.Ratings.Enjoyment is int e ? $"Plaisir de jeu {e} / 5" : string.Empty));
    }

    /// <summary>Vérifie qu'un débrief précédent n'affiche pas de plaisir de jeu.</summary>
    /// <param name="date">Le jour, JJ/MM.</param>
    [Then("le débrief précédent du {word} n'affiche pas de plaisir de jeu")]
    public void ThenPreviousHasNoEnjoyment(string date)
    {
        PreviousDebriefDto debrief = _state.Displayed!.Previous.Single(p => p.GameEndAt.ToString("dd/MM") == date);
        Assert.Null(debrief.Ratings.Enjoyment);
    }

    /// <summary>Vérifie le texte des débriefs précédents quand il n'y en a aucun.</summary>
    /// <param name="text">Le texte attendu.</param>
    [Then("les débriefs précédents affichent {string}")]
    public void ThenPreviousShows(string text)
    {
        Assert.Empty(_state.Displayed!.Previous);
        Assert.Equal("Premier débrief sur ce matchup", text);
    }

    /// <summary>Vérifie que le débrief de la partie terminée s'ouvre sur le bon matchup.</summary>
    /// <param name="matchup">Le titre attendu, ex. « Mordekaiser contre Teemo ».</param>
    [Then("le débrief {string} s'affiche")]
    public async Task ThenDebriefIsDisplayedAsync(string matchup)
    {
        // L'application relit la fin de partie toutes les quelques secondes, le temps que Riot publie la partie.
        await _context.SyncMatchesAsync();
        await _context.LoadLiveAsync();
        await DisplayAsync(Ended().MatchId);
        DebriefGameDto game = _state.Displayed!.Game;
        Assert.Equal(matchup, $"{game.Champion.Name} contre {game.Opponent.Name}");
    }

    /// <summary>Vérifie qu'aucun débrief ne s'ouvre.</summary>
    [Then("aucun débrief ne s'affiche")]
    public void ThenNoDebriefIsDisplayed() => Assert.Null(_context.LastLive.NotePrompt?.Game);

    /// <summary>Vérifie la pastille de l'onglet du débrief : un débrief attend.</summary>
    /// <param name="tab">L'onglet.</param>
    [Then("l'onglet {string} porte une pastille")]
    public void ThenTabHasDot(string tab) => Assert.NotNull(_context.LastLive.NotePrompt?.Game);

    /// <summary>Vérifie le résumé de la partie, écrit comme à l'écran.</summary>
    /// <param name="result">Le résultat.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="queue">La file.</param>
    /// <param name="score">Le score.</param>
    /// <param name="creepScore">Les CS.</param>
    /// <param name="gap">L'écart de CS avec l'adversaire.</param>
    /// <param name="duration">La durée.</param>
    /// <param name="leaguePoints">Les LP.</param>
    [Then("le résumé affiche {string}, {string}, {string}, {string}, {string}, {string}, {string} et {string}")]
    public void ThenSummaryShows(string result, string role, string queue, string score, string creepScore, string gap, string duration, string leaguePoints)
    {
        DebriefGameDto game = _state.Displayed!.Game;
        List<string> shown = new List<string>
        {
            game.Win ? "Victoire" : "Défaite",
            game.RoleLabel,
            game.QueueLabel,
            $"{game.Kills} / {game.Deaths} / {game.Assists}",
            $"{game.CreepScore} CS",
            Signed(game.CreepScore!.Value - game.OpponentCreepScore!.Value),
            $"{game.DurationSeconds / 60} min",
            $"{Signed(game.LeaguePointsChange!.Value)} LP"
        };

        Assert.Equal(new List<string> { result, role, queue, score, creepScore, gap, duration, leaguePoints }, shown);
    }

    /// <summary>Vérifie qu'aucun débrief n'est gardé pour la dernière partie du matchup.</summary>
    /// <param name="matchup">Le matchup, ex. « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    [Then("aucun débrief n'est enregistré pour le matchup {string} en {string}")]
    public async Task ThenNoDebriefIsStoredAsync(string matchup, string role)
    {
        await DisplayLatestAsync(matchup, role);
        Assert.False(_state.Displayed!.IsSaved);
    }

    private async Task DisplayLatestAsync(string matchup, string role)
    {
        string[] champions = matchup.Split(" vs ");
        List<RecentGameDto> recent = await _context.Client.GetFromJsonAsync<List<RecentGameDto>>("/api/matchup-notes/recent-games", ScenarioContextApi.JsonOptions) ?? new List<RecentGameDto>();
        RecentGameDto game = recent.First(g => g.Champion.Id == champions[0] && g.Opponent.Id == champions[1] && g.Role == RankParser.Role(role));
        await DisplayAsync(game.MatchId);
    }

    private async Task<DebriefRatingsDto> SavedRatingsAsync(string matchup, string role)
    {
        await DisplayLatestAsync(matchup, role);
        return _state.Displayed!.SavedRatings ?? throw new InvalidOperationException("Aucun débrief n'est enregistré pour cette partie.");
    }

    // Sans action du joueur, la valeur affichée est la note proposée.
    private string Shown(string criterion)
    {
        int? rating = _state.Touched.Contains(criterion) ? RatingKeys.Get(_state.Draft.Ratings, Key(criterion)) : Criterion(criterion).Suggestion;
        return rating is null ? "Non noté" : $"{rating} / 5";
    }

    private DebriefCriterionDto Criterion(string criterion) => _state.Displayed!.Criteria.Single(c => c.Label == criterion);

    private void Rate(string criterion, int? rating)
    {
        RatingKeys.Set(_state.Draft.Ratings, Key(criterion), rating);
        _state.Touched.Add(criterion);
    }

    private static (int From, int To) PhaseMinutes(string phase)
    {
        return phase switch
        {
            "Début de lane" => (0, LaneDuelBuilder.EarlyEndMinute),
            "Avant le niveau 6" => (LaneDuelBuilder.EarlyEndMinute, LaneDuelBuilder.SixMinute),
            "Après le niveau 6" => (LaneDuelBuilder.SixMinute, DebriefSuggestions.LaneEndMinute),
            _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, "Phase inconnue.")
        };
    }

    private static string Key(string criterion) => DebriefCriteria.Describe().Single(c => c.Label == criterion).Key;

    private bool HasEndedGame()
    {
        try
        {
            return _context.LastLive.NotePrompt?.Game is not null;
        }
        catch (InvalidOperationException)
        {
            // Aucune page n'a encore été ouverte dans ce scénario.
            return false;
        }
    }

    private RecentGameDto Ended()
    {
        RecentGameDto game = _context.LastLive.NotePrompt?.Game ?? throw new InvalidOperationException("Aucune partie terminée n'est annoncée.");
        _state.MatchId = game.MatchId;
        return game;
    }

    private async Task DisplayAsync(string matchId)
    {
        _context.LastResponse = await _context.Client.GetAsync($"{DebriefsUrl}/{matchId}");
        _context.LastResponse.EnsureSuccessStatusCode();
        _state.Displayed = await _context.ReadLastAsync<DebriefDto>();
    }

    private async Task SaveAsync()
    {
        _state.Draft.MatchId = Ended().MatchId;

        // L'écran envoie aussi les notes proposées auxquelles le joueur n'a pas touché.
        if (_state.Displayed?.Game.MatchId == _state.Draft.MatchId)
        {
            foreach (DebriefCriterionDto criterion in _state.Displayed.Criteria.Where(c => !_state.Touched.Contains(c.Label)))
            {
                RatingKeys.Set(_state.Draft.Ratings, criterion.Key, criterion.Suggestion);
            }
        }

        _context.LastResponse = await _context.Client.PostAsJsonAsync(DebriefsUrl, _state.Draft, ScenarioContextApi.JsonOptions);
    }

    // L'historique du débrief ouvert, ou à défaut celui de la page du matchup.
    private DebriefHistoryDto History()
    {
        return _state.Displayed?.History ?? _context.MatchupPage?.History ?? throw new InvalidOperationException("Ni débrief ni page de matchup ouverts.");
    }

    private static string Heading(PreviousDebriefDto debrief) => $"{debrief.GameEndAt:dd/MM} · {(debrief.Win ? "Victoire" : "Défaite")} · {debrief.Score}";

    private static string Count(int count, string word) => $"{count} {word}{(count > 1 ? "s" : string.Empty)}";

    private static string Signed(int value) => value > 0 ? $"+{value}" : value.ToString();
}
