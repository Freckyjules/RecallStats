using System.Globalization;
using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes du relevé automatique du rang et de la liste des joueurs suivis (US-1.5).</summary>
/// <remarks>Aucune étape ne charge l'écran des statistiques : les points viennent uniquement du relevé automatique.</remarks>
[Binding]
public class RankSurveySteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public RankSurveySteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Application fermée : plus rien n'interroge l'API, qui reste en marche.</summary>
    [Given("l'application est fermée")]
    public void GivenApplicationIsClosed()
    {
    }

    /// <summary>Riot tombe en panne pendant plusieurs vérifications, puis revient.</summary>
    /// <param name="minutes">Durée de la panne.</param>
    [Given("le service Riot a été indisponible pendant {int} minutes")]
    public async Task GivenRiotWasUnavailableAsync(int minutes)
    {
        _context.Riot.IsUnavailable = true;
        for (int elapsed = 0; elapsed < minutes; elapsed += 5)
        {
            await _context.SurveyRanksAsync();
        }

        _context.Riot.IsUnavailable = false;
    }

    /// <summary>La clé Riot a changé : l'identifiant du joueur aussi, et l'ancien est refusé.</summary>
    /// <param name="riotId">Le joueur.</param>
    [Given("Riot a changé l'identifiant interne de {string}")]
    public void GivenRiotChangedPlayerId(string riotId) => _context.Riot.RenewPuuid(riotId, "EUW");

    /// <summary>Joue des parties de 30 minutes ; l'API vérifie le rang après chacune.</summary>
    /// <param name="riotId">Le joueur.</param>
    /// <param name="queue">La file.</param>
    /// <param name="table">Colonnes résultat, champion, rang, lp.</param>
    [When("{string} enchaîne les parties suivantes en {string} :")]
    public async Task WhenPlayerChainsGamesAsync(string riotId, string queue, Table table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            _context.Time.Advance(TimeSpan.FromMinutes(30));
            _context.Riot.PlayGame(RankParser.Queue(queue), _context.Time.GetUtcNow(), row["résultat"] == "Victoire", row["champion"]);
            (string tier, string division) = RankParser.Rank(row["rang"]);
            _context.Riot.SetRank(RankParser.Queue(queue), tier, division, int.Parse(row["lp"], CultureInfo.InvariantCulture));
            await _context.SurveyRanksAsync();
        }
    }

    /// <summary>Vérifie la liste des joueurs suivis.</summary>
    /// <param name="first">Premier joueur, par ordre alphabétique.</param>
    /// <param name="second">Second joueur.</param>
    [Then("les joueurs suivis sont {string} et {string}")]
    public async Task ThenTrackedPlayersAreAsync(string first, string second) => Assert.Equal(new[] { first, second }, await TrackedPlayersAsync());

    /// <summary>Vérifie qu'un seul joueur est suivi.</summary>
    /// <param name="riotId">Le joueur attendu.</param>
    [Then("le seul joueur suivi est {string}")]
    public async Task ThenOnlyTrackedPlayerIsAsync(string riotId) => Assert.Equal(new[] { riotId }, await TrackedPlayersAsync());

    private async Task<IEnumerable<string>> TrackedPlayersAsync()
    {
        List<TrackedAccountDto>? players = await _context.Client.GetFromJsonAsync<List<TrackedAccountDto>>("/api/tracked-account/all", ScenarioContextApi.JsonOptions);
        return (players ?? new List<TrackedAccountDto>()).Select(p => p.RiotId);
    }
}
