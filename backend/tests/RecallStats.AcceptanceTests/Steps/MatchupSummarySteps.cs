using System.Globalization;
using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes du bilan d'un matchup (US-3.6), jouées sur l'API.</summary>
[Binding]
public class MatchupSummarySteps
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    private readonly ScenarioContextApi _context;
    private readonly MatchupPageSteps _pageSteps;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="pageSteps">Les étapes de la page d'un matchup, pour l'ouvrir.</param>
    public MatchupSummarySteps(ScenarioContextApi context, MatchupPageSteps pageSteps)
    {
        _context = context;
        _pageSteps = pageSteps;
    }

    /// <summary>Des parties du matchup ont été jouées, avec leur détail, une par ligne.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="matchup">Le matchup, ex. « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Colonnes date, résultat, score, CS et CS adversaire.</param>
    [Given("{string} a joué les parties suivantes sur le matchup {string} en {string} :")]
    public async Task GivenGamesPlayedAsync(string riotId, string matchup, string role, Table table)
    {
        string[] champions = matchup.Split(" vs ");
        foreach (DataTableRow row in table.Rows)
        {
            _context.AdvanceTo(new DateTimeOffset(RankParser.Date(row["date"]).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero));
            int[] score = row["score"].Split(" / ").Select(int.Parse).ToArray();
            _context.Riot.NextDetails = new MatchDetails
            {
                Kills = score[0],
                Deaths = score[1],
                Assists = score[2],
                CreepScore = int.Parse(row["CS"]),
                DurationSeconds = 30 * 60,
                Opponent = new OpponentDetails { CreepScore = int.Parse(row["CS adversaire"]) }
            };
            _context.Riot.AddMatch(MatchQueue.SoloDuo, _context.Time.GetUtcNow().AddMinutes(-2), row["résultat"] == "Victoire", champions[0], champions[1], RankParser.Role(role));
        }

        await _context.SyncMatchesAsync();
    }

    /// <summary>Le joueur a gagné une partie des parties jouées sur le matchup.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="wins">Victoires.</param>
    /// <param name="games">Parties.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a gagné {int} parties sur {int} sur le matchup {string} en {string}")]
    public async Task GivenRecordAsync(string riotId, int wins, int games, string matchup, string role)
    {
        string[] champions = matchup.Split(" vs ");
        for (int i = 0; i < games; i++)
        {
            _context.Time.Advance(TimeSpan.FromHours(1));
            _context.Riot.AddMatch(MatchQueue.SoloDuo, _context.Time.GetUtcNow().AddMinutes(-2), i < wins, champions[0], champions[1], RankParser.Role(role));
        }

        await _context.SyncMatchesAsync();
    }

    /// <summary>Ouvre la page d'un matchup.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [When("j'ouvre la page du matchup {string} en {string}")]
    public async Task WhenIOpenMatchupPageAsync(string matchup, string role) => await _pageSteps.GivenPageIsOpenAsync(matchup, role);

    /// <summary>Vérifie les quatre cases du bilan, écrites comme à l'écran.</summary>
    /// <param name="games">Les parties.</param>
    /// <param name="rate">Le taux de victoires.</param>
    /// <param name="record">Les victoires et défaites.</param>
    /// <param name="score">Le score moyen.</param>
    /// <param name="gap">L'écart de CS moyen.</param>
    [Then("le bilan affiche {string}, {string}, {string}, {string} et {string}")]
    public void ThenSummaryShows(string games, string rate, string record, string score, string gap)
    {
        MatchupDto matchup = Page();
        Assert.Equal(new[] { games, rate, record }, Record(matchup));
        Assert.Equal(score, $"{One(matchup.AverageKills)} / {One(matchup.AverageDeaths)} / {One(matchup.AverageAssists)}");
        double average = matchup.AverageCreepScoreGap ?? throw new InvalidOperationException("Aucun écart de CS.");
        long rounded = (long)Math.Round(average, MidpointRounding.AwayFromZero);
        Assert.Equal(gap, rounded > 0 ? $"+{rounded}" : rounded.ToString(French));
    }

    /// <summary>Vérifie la couleur du taux de victoires : orange de 49 à 51 %, vert au-dessus, rouge en dessous.</summary>
    /// <param name="rate">Le taux affiché.</param>
    /// <param name="color">La couleur attendue.</param>
    [Then("le taux de victoires {string} est en {word}")]
    public void ThenRateColorIs(string rate, string color)
    {
        MatchupDto matchup = Page();
        Assert.Equal(rate, Record(matchup)[1]);
        string shown = matchup.WinRate > 51 ? "vert" : matchup.WinRate < 49 ? "rouge" : "orange";
        Assert.Equal(color, shown);
    }

    /// <summary>Vérifie le bilan affiché pendant la partie.</summary>
    /// <param name="games">Les parties.</param>
    /// <param name="rate">Le taux de victoires.</param>
    /// <param name="record">Les victoires et défaites.</param>
    [Then("l'écran \"Partie en cours\" affiche le bilan {string}, {string} et {string}")]
    public void ThenLiveSummaryShows(string games, string rate, string record)
    {
        MatchupDto matchup = _context.LastLive.Matchup ?? throw new InvalidOperationException("Aucun matchup pendant la partie.");
        Assert.Equal(new[] { games, rate, record }, Record(matchup));
    }

    /// <summary>Vérifie les notes de la page du matchup : entête avec le score, texte et plaisir de jeu.</summary>
    /// <param name="table">Colonnes entête, note et plaisir de jeu.</param>
    [Then("les notes du matchup sont, dans cet ordre :")]
    public async Task ThenMatchupNotesAreAsync(Table table)
    {
        MatchupDto matchup = Page();
        string url = $"/api/matchup-notes?championId={matchup.Champion.Id}&opponentId={matchup.Opponent.Id}&role={matchup.Role}";
        List<MatchupNoteDto> notes = await _context.Client.GetFromJsonAsync<List<MatchupNoteDto>>(url, ScenarioContextApi.JsonOptions) ?? new List<MatchupNoteDto>();

        Assert.Equal(table.Rows.Select(r => r["entête"]), notes.Select(n => n.Score is null ? n.Heading : $"{n.Heading} · {n.Score}"));
        Assert.Equal(table.Rows.Select(r => r["note"]), notes.Select(n => n.Text));
        Assert.Equal(table.Rows.Select(r => r["plaisir de jeu"]), notes.Select(n => n.Enjoyment is int e ? $"Plaisir de jeu {e} / 5" : string.Empty));
    }

    private MatchupDto Page() => _context.MatchupPage ?? throw new InvalidOperationException("La page du matchup n'est pas ouverte.");

    private static string[] Record(MatchupDto matchup)
    {
        return new[]
        {
            $"{matchup.Games} partie{(matchup.Games > 1 ? "s" : string.Empty)}",
            $"{Math.Round(matchup.WinRate, MidpointRounding.AwayFromZero)} %",
            $"{matchup.Wins} V · {matchup.Games - matchup.Wins} D"
        };
    }

    private static string One(double? value) => value is double v ? v.ToString("0.0", French) : "--";
}
