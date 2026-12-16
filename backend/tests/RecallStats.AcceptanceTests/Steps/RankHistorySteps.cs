using System.Globalization;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de l'évolution du rang (US-1.4), jouées sur l'API.</summary>
/// <remarks>
/// L'historique d'un scénario est rejoué partie par partie : le rang change chez le faux Riot, puis l'application se met à jour,
/// comme elle le fait toutes les 2 minutes. C'est donc le vrai relevé du rang qui est testé.
/// </remarks>
[Binding]
public class RankHistorySteps
{
    /// <summary>Message affiché quand la courbe a moins de deux points.</summary>
    public const string NotEnoughPointsMessage = "Pas encore assez de parties pour tracer l'évolution";

    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public RankHistorySteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Rejoue des parties : chaque ligne donne la date, le résultat, le champion et le rang atteint.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">La file.</param>
    /// <param name="table">Colonnes date, résultat, champion, rang, lp.</param>
    [Given("l'historique de {string} en {string} contient les parties suivantes :")]
    public async Task GivenHistoryContainsGamesAsync(string riotId, string queue, Table table)
    {
        int gameOfDay = 0;
        DateOnly? previousDay = null;
        foreach (DataTableRow row in table.Rows)
        {
            DateOnly day = RankParser.Date(row["date"]);
            gameOfDay = day == previousDay ? gameOfDay + 1 : 0;
            previousDay = day;
            DateTimeOffset playedAt = new DateTimeOffset(day.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero).AddMinutes(40 * gameOfDay);
            await PlayGameAsync(queue, playedAt, row["résultat"] == "Victoire", row["champion"], row["rang"], int.Parse(row["lp"], CultureInfo.InvariantCulture));
        }
    }

    /// <summary>Une partie il y a 40 jours, puis cinq parties ces derniers jours.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">La file.</param>
    [Given("l'historique de {string} en {string} contient une partie il y a 40 jours et 5 parties pendant les 30 derniers jours")]
    public async Task GivenOldGameAndRecentGamesAsync(string riotId, string queue)
    {
        DateTimeOffset start = _context.Time.GetUtcNow().AddHours(1);
        await PlayGameAsync(queue, start, true, "Ahri", "Or II", 20);
        for (int day = 36; day <= 40; day++)
        {
            await PlayGameAsync(queue, start.AddDays(day), true, "Ahri", "Or II", 20 + day);
        }
    }

    /// <summary>Un nombre donné de parties sur la période ; aucune partie, aucun relevé.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">La file.</param>
    /// <param name="count">Nombre de parties.</param>
    [Given(@"^l'historique de ""(.*)"" en ""(.*)"" contient (\d+) partie\(s\) sur la période choisie$")]
    public async Task GivenHistoryContainsCountAsync(string riotId, string queue, int count)
    {
        DateTimeOffset start = _context.Time.GetUtcNow().AddHours(1);
        for (int i = 0; i < count; i++)
        {
            await PlayGameAsync(queue, start.AddHours(i), true, "Ahri", "Or II", 40 + i);
        }
    }

    /// <summary>Le premier relevé du rang a eu lieu à une date donnée.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="date">Le jour du premier relevé, JJ/MM/AAAA.</param>
    [Given("l'application enregistre le rang de {string} depuis le {word}")]
    public async Task GivenRankRecordedSinceAsync(string riotId, string date)
    {
        _context.AdvanceTo(new DateTimeOffset(RankParser.Date(date).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero));
        (string tier, string division) = RankParser.Rank("Or II");
        _context.Riot.SetRank(RankedQueue.SoloDuo, tier, division, 45);
        await _context.LoadStatsAsync();
    }

    /// <summary>Ouvre la courbe : Solo/Duo et par partie par défaut.</summary>
    [When("j'ouvre l'évolution de mon rang")]
    public async Task WhenIOpenRankHistoryAsync() => await _context.LoadHistoryAsync();

    /// <summary>Choisit la file tracée.</summary>
    /// <param name="queue">« Solo/Duo » ou « Flex ».</param>
    [When("je choisis la file {string} pour l'évolution")]
    public async Task WhenIChooseQueueAsync(string queue) => await _context.LoadHistoryAsync(queue: RankParser.Queue(queue).ToString());

    /// <summary>Choisit l'affichage par partie ou par jour.</summary>
    /// <param name="view">« Par partie » ou « Par jour ».</param>
    [When("je choisis l'affichage {string}")]
    public async Task WhenIChooseViewAsync(string view) => await _context.LoadHistoryAsync(view: ParseView(view).ToString());

    /// <summary>Survole le point d'un jour qui correspond à un rang.</summary>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    /// <param name="rank">Le rang du point, ex. « Or II 63 LP ».</param>
    [When("je survole le point du {word} à {string}")]
    public async Task WhenIHoverPointWithRankAsync(string date, string rank)
    {
        RankHistoryDto history = await _context.CurrentHistoryAsync();
        _context.HoveredPoint = history.Points.Single(p => p.Date == RankParser.Date(date) && RankText(p) == rank);
    }

    /// <summary>Survole le point d'un jour.</summary>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    [When("je survole le point du {word}")]
    public async Task WhenIHoverPointAsync(string date)
    {
        RankHistoryDto history = await _context.CurrentHistoryAsync();
        _context.HoveredPoint = history.Points.Single(p => p.Date == RankParser.Date(date));
    }

    /// <summary>Vérifie la file tracée.</summary>
    /// <param name="queue">La file attendue.</param>
    [Then("la file sélectionnée pour l'évolution est {string}")]
    public async Task ThenSelectedQueueIsAsync(string queue) => Assert.Equal(RankParser.Queue(queue), (await _context.CurrentHistoryAsync()).Queue);

    /// <summary>Vérifie l'affichage choisi.</summary>
    /// <param name="view">L'affichage attendu.</param>
    [Then("l'affichage sélectionné est {string}")]
    public async Task ThenSelectedViewIsAsync(string view) => Assert.Equal(ParseView(view), (await _context.CurrentHistoryAsync()).View);

    /// <summary>Vérifie le nombre de points de la courbe.</summary>
    /// <param name="count">Nombre attendu.</param>
    [Then("la courbe affiche {int} point(s)")]
    public async Task ThenCurveHasPointsAsync(int count) => Assert.Equal(count, (await _context.CurrentHistoryAsync()).Points.Count);

    /// <summary>Vérifie le rang du dernier point.</summary>
    /// <param name="rank">Le rang attendu, ex. « Argent I 62 LP ».</param>
    [Then("le dernier point correspond à {string}")]
    public async Task ThenLastPointIsAsync(string rank) => Assert.Equal(rank, RankText((await _context.CurrentHistoryAsync()).Points[^1]));

    /// <summary>Vérifie le rang du point d'un jour.</summary>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    /// <param name="rank">Le rang attendu.</param>
    [Then("le point du {word} correspond à {string}")]
    public async Task ThenPointOfDayIsAsync(string date, string rank)
    {
        RankHistoryDto history = await _context.CurrentHistoryAsync();

        Assert.Equal(rank, RankText(history.Points.Single(p => p.Date == RankParser.Date(date))));
    }

    /// <summary>Vérifie qu'un point est placé plus haut qu'un autre sur la courbe.</summary>
    /// <param name="higher">Le rang du point attendu plus haut.</param>
    /// <param name="lower">Le rang du point attendu plus bas.</param>
    [Then("le point {string} est plus haut que le point {string}")]
    public async Task ThenPointIsHigherAsync(string higher, string lower)
    {
        List<RankPointDto> points = (await _context.CurrentHistoryAsync()).Points;

        Assert.True(points.Single(p => RankText(p) == higher).Score > points.Single(p => RankText(p) == lower).Score);
    }

    /// <summary>Vérifie les divisions affichées sur l'axe.</summary>
    /// <param name="first">Une division attendue.</param>
    /// <param name="second">Une autre division attendue.</param>
    [Then("l'axe affiche les divisions {string} et {string}")]
    public async Task ThenAxisShowsDivisionsAsync(string first, string second)
    {
        List<string> labels = (await _context.CurrentHistoryAsync()).Axis.Select(m => m.Label).ToList();

        Assert.Contains(first, labels);
        Assert.Contains(second, labels);
    }

    /// <summary>Vérifie que deux jours ont un point.</summary>
    /// <param name="first">Premier jour, JJ/MM/AAAA.</param>
    /// <param name="second">Second jour, JJ/MM/AAAA.</param>
    [Then("la courbe affiche des points le {word} et le {word}")]
    public async Task ThenCurveHasPointsOnAsync(string first, string second)
    {
        List<DateOnly> dates = (await _context.CurrentHistoryAsync()).Points.Select(p => p.Date).ToList();

        Assert.Equal(new[] { RankParser.Date(first), RankParser.Date(second) }, dates);
    }

    /// <summary>Vérifie les jours nommés sous la courbe : un par jour joué, comme à l'écran (« mar 1 »).</summary>
    /// <param name="first">Nom du premier jour.</param>
    /// <param name="second">Nom du second jour.</param>
    [Then("sous la courbe, les jours sont {string} et {string}")]
    public async Task ThenCurveDaysAreAsync(string first, string second)
    {
        string[] weekDays = new string[] { "dim", "lun", "mar", "mer", "jeu", "ven", "sam" };
        List<string> days = (await _context.CurrentHistoryAsync()).Points
            .Select(p => p.Date)
            .Distinct()
            .Select(d => $"{weekDays[(int)d.DayOfWeek]} {d.Day}")
            .ToList();

        Assert.Equal(new[] { first, second }, days);
    }

    /// <summary>Vérifie qu'un jour n'a pas de point.</summary>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    [Then("la courbe n'affiche pas de point le {word}")]
    public async Task ThenCurveHasNoPointOnAsync(string date)
    {
        RankHistoryDto history = await _context.CurrentHistoryAsync();

        Assert.DoesNotContain(history.Points, p => p.Date == RankParser.Date(date));
    }

    /// <summary>Vérifie le détail d'un point en affichage par partie.</summary>
    /// <param name="date">Date attendue.</param>
    /// <param name="rank">Rang attendu.</param>
    /// <param name="change">Gain ou perte attendu.</param>
    /// <param name="result">Résultat attendu.</param>
    /// <param name="champion">Champion attendu.</param>
    [Then("le détail affiche {string}, {string}, {string}, {string} et {string}")]
    public void ThenDetailShowsGame(string date, string rank, string change, string result, string champion)
    {
        Assert.Equal(new[] { date, rank, change, result, champion }, Detail(_context.HoveredPoint));
    }

    /// <summary>Vérifie le détail d'un point en affichage par jour.</summary>
    /// <param name="date">Date attendue.</param>
    /// <param name="rank">Rang attendu.</param>
    /// <param name="change">Gain ou perte attendu.</param>
    [Then("le détail affiche {string}, {string} et {string}")]
    public void ThenDetailShowsDay(string date, string rank, string change)
    {
        Assert.Equal(new[] { date, rank, change }, Detail(_context.HoveredPoint));
    }

    private async Task PlayGameAsync(string queue, DateTimeOffset playedAt, bool win, string champion, string rank, int leaguePoints)
    {
        RankedQueue rankedQueue = RankParser.Queue(queue);
        _context.AdvanceTo(playedAt);
        (string tier, string division) = RankParser.Rank(rank);
        _context.Riot.SetRank(rankedQueue, tier, division, leaguePoints);
        _context.Riot.PlayGame(rankedQueue, playedAt.AddMinutes(-2), win, champion);
        await _context.LoadStatsAsync();
    }

    // Le détail tel que l'écran l'affiche au survol : la date, le rang, l'écart de LP, puis le résultat et le champion s'ils sont connus.
    private static List<string> Detail(RankPointDto point)
    {
        List<string> detail = new List<string> { point.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), RankText(point) };
        if (point.LeaguePointsChange is int change)
        {
            detail.Add(change > 0 ? $"+{change} LP" : $"{change} LP");
        }

        if (point.Win is bool win)
        {
            detail.Add(win ? "Victoire" : "Défaite");
        }

        if (point.ChampionName is not null)
        {
            detail.Add(point.ChampionName);
        }

        return detail;
    }

    private static string RankText(RankPointDto point) => $"{point.RankLabel} {point.LeaguePoints} LP";

    private static RankHistoryView ParseView(string view) => view == "Par jour" ? RankHistoryView.PerDay : RankHistoryView.PerGame;
}
