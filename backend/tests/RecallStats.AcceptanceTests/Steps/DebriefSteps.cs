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

    /// <summary>Écrit le point clé puis enregistre le débrief.</summary>
    /// <param name="keyPoint">Le point clé.</param>
    [When("j'écris le point clé {string} et que j'enregistre le débrief")]
    public async Task WhenIWriteKeyPointAsync(string keyPoint)
    {
        _state.Draft.KeyPoint = keyPoint;
        await SaveAsync();
    }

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
        if (!_state.Touched.Contains(criterion))
        {
            // Sans action du joueur, la valeur affichée est la note proposée : elle vient avec US-6.3.
            throw new PendingStepException();
        }

        int? rating = RatingKeys.Get(_state.Draft.Ratings, Key(criterion));
        Assert.Equal(shown, rating is null ? "Non noté" : $"{rating} / 5");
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

    private void Rate(string criterion, int? rating)
    {
        RatingKeys.Set(_state.Draft.Ratings, Key(criterion), rating);
        _state.Touched.Add(criterion);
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
        _context.LastResponse = await _context.Client.PostAsJsonAsync(DebriefsUrl, _state.Draft, ScenarioContextApi.JsonOptions);
    }

    private static string Signed(int value) => value > 0 ? $"+{value}" : value.ToString();
}
