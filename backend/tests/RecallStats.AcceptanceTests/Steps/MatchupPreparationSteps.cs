using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la page « Préparer un matchup » (US-3.4), jouées sur l'API.</summary>
[Binding]
public class MatchupPreparationSteps
{
    private readonly ScenarioContextApi _context;
    private MatchupOverviewDto _overview;
    private List<MatchupSummaryDto> _against;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public MatchupPreparationSteps(ScenarioContextApi context)
    {
        _context = context;
        _overview = new MatchupOverviewDto();
        _against = new List<MatchupSummaryDto>();
    }

    /// <summary>Ouvre la page, sans rien chercher.</summary>
    [When("j'ouvre la page de préparation")]
    public async Task WhenIOpenPageAsync()
    {
        _overview = await _context.Client.GetFromJsonAsync<MatchupOverviewDto>("/api/matchups/overview", ScenarioContextApi.JsonOptions) ?? new MatchupOverviewDto();
    }

    /// <summary>Cherche un adversaire en laissant son champion vide.</summary>
    /// <param name="opponent">L'adversaire.</param>
    /// <param name="role">Le rôle.</param>
    [When("je cherche l'adversaire {string} en {string} sans choisir mon champion")]
    public async Task WhenISearchOpponentAsync(string opponent, string role)
    {
        string url = $"/api/matchups/against?opponentId={opponent}&role={RankParser.Role(role)}";
        _against = await _context.Client.GetFromJsonAsync<List<MatchupSummaryDto>>(url, ScenarioContextApi.JsonOptions) ?? new List<MatchupSummaryDto>();
    }

    /// <summary>Vérifie la liste des matchups les plus joués.</summary>
    /// <param name="table">Colonnes matchup, rôle, parties, pourcentage.</param>
    [Then("mes matchups les plus joués sont, dans cet ordre :")]
    public void ThenMostPlayedAre(Table table)
    {
        Assert.Equal(
            table.Rows.Select(r => $"{r["matchup"]} {r["rôle"]} {r["parties"]} {r["pourcentage"]}"),
            _overview.MostPlayed.Select(m => $"{NameOf(m)} {m.RoleLabel} {m.Games} {RankParser.Percentage(m.WinRate)}"));
    }

    /// <summary>Vérifie qu'un seul matchup est difficile.</summary>
    /// <param name="matchup">Le matchup attendu.</param>
    [Then("le seul matchup difficile est {string}")]
    public void ThenOnlyDifficultIs(string matchup) => Assert.Equal(matchup, NameOf(Assert.Single(_overview.Difficult)));

    /// <summary>Vérifie qu'un seul matchup est un point fort.</summary>
    /// <param name="matchup">Le matchup attendu.</param>
    [Then("le seul point fort est {string}")]
    public void ThenOnlyStrengthIs(string matchup) => Assert.Equal(matchup, NameOf(Assert.Single(_overview.Strengths)));

    /// <summary>Vérifie qu'aucun matchup n'est difficile, alors que des parties ont été jouées.</summary>
    [Then("aucun matchup difficile n'est affiché")]
    public void ThenNoDifficult()
    {
        Assert.NotEmpty(_overview.MostPlayed);
        Assert.Empty(_overview.Difficult);
    }

    /// <summary>Vérifie qu'aucun matchup n'est un point fort.</summary>
    [Then("aucun point fort n'est affiché")]
    public void ThenNoStrength() => Assert.Empty(_overview.Strengths);

    /// <summary>Vérifie qu'un matchup difficile n'a pas de note.</summary>
    /// <param name="matchup">Le matchup.</param>
    [Then("le matchup difficile {string} est signalé sans note")]
    public void ThenDifficultHasNoNote(string matchup) => ThenDifficultHasNotes(matchup, 0);

    /// <summary>Vérifie le nombre de notes d'un matchup difficile.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="count">Le nombre attendu.</param>
    [Then("le matchup difficile {string} a {int} note")]
    public void ThenDifficultHasNotes(string matchup, int count) => Assert.Equal(count, Assert.Single(_overview.Difficult, m => NameOf(m) == matchup).NotesCount);

    /// <summary>Vérifie mes champions contre l'adversaire cherché.</summary>
    /// <param name="table">Colonnes champion, parties, pourcentage.</param>
    [Then("mes champions contre cet adversaire sont, dans cet ordre :")]
    public void ThenChampionsAgainstAre(Table table)
    {
        Assert.Equal(
            table.Rows.Select(r => $"{r["champion"]} {r["parties"]} {r["pourcentage"]}"),
            _against.Select(m => $"{m.Champion.Name} {m.Games} {RankParser.Percentage(m.WinRate)}"));
    }

    /// <summary>Vérifie que l'adversaire n'a jamais été affronté.</summary>
    [Then("aucun de mes champions n'est affiché contre cet adversaire")]
    public void ThenNoChampionAgainst() => Assert.Empty(_against);

    private static string NameOf(MatchupSummaryDto matchup) => $"{matchup.Champion.Name} vs {matchup.Opponent.Name}";
}
