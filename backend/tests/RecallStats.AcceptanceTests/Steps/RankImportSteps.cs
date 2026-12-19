using System.Globalization;
using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de l'import d'un historique de rang (US-1.11), jouées sur l'API.</summary>
[Binding]
public class RankImportSteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public RankImportSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Envoie l'historique lu par l'application PC.</summary>
    /// <param name="table">Colonnes file, date, rang, lp.</param>
    [Given("j'ai importé l'historique suivant :")]
    [When("j'importe l'historique suivant :")]
    public async Task WhenIImportHistoryAsync(Table table)
    {
        RankImportRequestDto request = new RankImportRequestDto();
        foreach (DataTableRow row in table.Rows)
        {
            (string tier, string division) = RankParser.Rank(row["rang"]);
            request.Points.Add(new ImportedRankDto
            {
                Queue = RankParser.Queue(row["file"]),
                Tier = tier,
                Division = division,
                LeaguePoints = int.Parse(row["lp"], CultureInfo.InvariantCulture),
                RecordedAt = new DateTimeOffset(RankParser.Date(row["date"]).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero)
            });
        }

        // On importe toujours du passé : l'horloge se place après le dernier rang lu.
        _context.AdvanceTo(request.Points.Max(p => p.RecordedAt).AddDays(1));
        _context.LastResponse = await _context.Client.PostAsJsonAsync("/api/rank-history/import", request, ScenarioContextApi.JsonOptions);
        _context.LastResponse.EnsureSuccessStatusCode();
    }

    /// <summary>Vérifie le bilan de l'import.</summary>
    /// <param name="added">Relevés ajoutés.</param>
    /// <param name="ignored">Relevés ignorés.</param>
    [Then(@"^l'import annonce (\d+) relevés? ajoutés? et (\d+) ignorés?$")]
    public async Task ThenImportReportsAsync(int added, int ignored)
    {
        RankImportResultDto result = await _context.ReadLastAsync<RankImportResultDto>();

        Assert.Equal((added, ignored), (result.Added, result.Ignored));
    }
}
