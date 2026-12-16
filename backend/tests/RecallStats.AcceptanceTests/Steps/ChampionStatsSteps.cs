using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes des statistiques par champion (US-1.10), jouées sur l'API.</summary>
[Binding]
public class ChampionStatsSteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public ChampionStatsSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Joue des parties avec un champion pendant la saison, il y a plus de 30 jours.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="wins">Nombre de victoires.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a joué {int} parties avec {string} dont {int} victoires en {string} pendant la saison en cours")]
    public void GivenSeasonGames(string riotId, int games, string champion, int wins, string queue) => AddGames(games, champion, wins, queue, 45);

    /// <summary>Joue des parties avec un champion ces derniers jours, et une plus ancienne que la période doit écarter.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="wins">Nombre de victoires.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a joué {int} parties avec {string} dont {int} victoires en {string} pendant les 30 derniers jours")]
    public void GivenRecentGames(string riotId, int games, string champion, int wins, string queue)
    {
        AddGames(games, champion, wins, queue, 5);
        AddGames(1, champion, 1, queue, 45);
    }

    /// <summary>Ajoute une partie annulée en remake avec un champion.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    [Given("{string} a joué une partie avec {string} annulée en remake")]
    public void GivenRemake(string riotId, string champion)
    {
        _context.Riot.AddMatch(MatchQueue.SoloDuo, _context.Time.GetUtcNow().AddDays(-1), false, championName: champion, isRemake: true);
    }

    /// <summary>Ouvre les stats par champion.</summary>
    [When("j'ouvre mes champions")]
    public async Task WhenIOpenChampionStatsAsync() => await _context.LoadChampionStatsAsync();

    /// <summary>Ouvre les stats par champion sur un type de partie.</summary>
    /// <param name="queue">« Toutes », « Solo/Duo », « Flex » ou « Normale ».</param>
    [When("j'ouvre mes champions en {string}")]
    public async Task WhenIOpenChampionStatsInQueueAsync(string queue) => await _context.LoadChampionStatsAsync(queue == "Toutes" ? string.Empty : RankParser.MatchQueue(queue).ToString());

    /// <summary>Vérifie la liste des champions, dans l'ordre.</summary>
    /// <param name="table">Colonnes champion, parties, victoires, défaites, pourcentage.</param>
    [Then("mes champions sont, dans cet ordre :")]
    public void ThenChampionsAre(Table table)
    {
        Assert.Equal(
            table.Rows.Select(r => $"{r["champion"]} {r["parties"]} {r["victoires"]} {r["défaites"]} {r["pourcentage"]}"),
            _context.LastChampionStats.Champions.Select(c => $"{c.Champion.Name} {c.Games} {c.Wins} {c.Losses} {RankParser.Percentage(c.WinRate)}"));
    }

    /// <summary>Vérifie l'ordre des champions.</summary>
    /// <param name="champions">Les champions attendus, séparés par des virgules.</param>
    [Then("mes champions sont affichés dans l'ordre {string}")]
    public void ThenChampionsAreOrdered(string champions) => Assert.Equal(champions, string.Join(", ", _context.LastChampionStats.Champions.Select(c => c.Champion.Name)));

    /// <summary>Vérifie le bilan d'un champion.</summary>
    /// <param name="champion">Le champion.</param>
    /// <param name="games">Nombre de parties attendu.</param>
    /// <param name="percentage">Pourcentage attendu.</param>
    [Then("le champion {string} affiche {int} parties et un pourcentage de victoires de {string}")]
    public void ThenChampionShows(string champion, int games, string percentage)
    {
        ChampionStatsRowDto row = Row(champion);

        Assert.Equal(games, row.Games);
        Assert.Equal(percentage, RankParser.Percentage(row.WinRate));
    }

    private void AddGames(int games, string champion, int wins, string queue, int daysAgo)
    {
        for (int i = 0; i < games; i++)
        {
            _context.Riot.AddMatch(RankParser.MatchQueue(queue), _context.Time.GetUtcNow().AddDays(-daysAgo).AddMinutes(-40 * i), i < wins, championName: champion);
        }
    }

    private ChampionStatsRowDto Row(string champion) => _context.LastChampionStats.Champions.Single(c => c.Champion.Name == champion);
}
