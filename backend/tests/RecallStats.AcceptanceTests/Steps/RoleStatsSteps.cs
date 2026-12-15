using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes des statistiques par rôle (US-1.3), jouées sur l'API.</summary>
[Binding]
public class RoleStatsSteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public RoleStatsSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Joue des parties dans un rôle pendant la saison, il y a plus de 30 jours.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="wins">Nombre de victoires.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a joué {int} parties en {string} dont {int} victoires en {string} pendant la saison en cours")]
    public void GivenSeasonGames(string riotId, int games, string role, int wins, string queue) => AddGames(games, role, wins, queue, 45);

    /// <summary>Joue des parties dans un rôle ces derniers jours.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="wins">Nombre de victoires.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a joué {int} parties en {string} dont {int} victoires en {string} pendant les 30 derniers jours")]
    public void GivenRecentGames(string riotId, int games, string role, int wins, string queue)
    {
        AddGames(games, role, wins, queue, 5);

        // Une partie plus ancienne, que la période doit écarter.
        AddGames(1, role, 1, queue, 45);
    }

    /// <summary>Aucune partie dans un rôle : rien à déclarer chez le faux Riot.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} n'a joué aucune partie en {string} en {string} pendant la saison en cours")]
    public void GivenNoGameInRole(string riotId, string role, string queue)
    {
    }

    /// <summary>Le rôle demandé n'est pas celui joué : Riot ne renvoie que le rôle joué.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="requested">Le rôle demandé.</param>
    /// <param name="played">Le rôle joué.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a demandé le rôle {string} mais a joué {string} dans une partie gagnée en {string}")]
    public void GivenSwappedRole(string riotId, string requested, string played, string queue) => AddGames(1, played, 1, queue, 2);

    /// <summary>Ajoute une partie annulée en remake.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a joué une partie en {string} annulée en remake")]
    public void GivenRemake(string riotId, string role)
    {
        _context.Riot.AddMatch(MatchQueue.SoloDuo, _context.Time.GetUtcNow().AddDays(-1), false, role: RankParser.Role(role), isRemake: true);
    }

    /// <summary>Ouvre les stats par rôle.</summary>
    [When("j'ouvre mes statistiques par rôle")]
    public async Task WhenIOpenRoleStatsAsync() => await _context.LoadRoleStatsAsync();

    /// <summary>Choisit le type de partie.</summary>
    /// <param name="queue">« Toutes », « Solo/Duo », « Flex » ou « Normale ».</param>
    [When("je choisis le type de partie {string}")]
    public async Task WhenIChooseQueueAsync(string queue) => await _context.LoadRoleStatsAsync(queue == "Toutes" ? string.Empty : RankParser.MatchQueue(queue).ToString());

    /// <summary>Vérifie le bilan d'un rôle.</summary>
    /// <param name="role">Le rôle.</param>
    /// <param name="games">Nombre de parties attendu.</param>
    /// <param name="percentage">Pourcentage attendu.</param>
    [Then("le rôle {string} affiche {int} parties et un pourcentage de victoires de {string}")]
    public void ThenRoleShows(string role, int games, string percentage)
    {
        RoleStatsRowDto row = Row(role);

        Assert.Equal(games, row.Games);
        Assert.Equal(percentage, RankParser.Percentage(row.WinRate));
    }

    /// <summary>Vérifie l'ordre des rôles.</summary>
    /// <param name="roles">Les rôles attendus, séparés par des virgules.</param>
    [Then("les rôles sont affichés dans l'ordre {string}")]
    public void ThenRolesAreOrdered(string roles) => Assert.Equal(roles, string.Join(", ", _context.LastRoleStats.Roles.Select(r => r.RoleLabel)));

    /// <summary>Vérifie le nombre de parties et le pourcentage affichés pour un rôle, « -- % » sans partie.</summary>
    /// <param name="role">Le rôle.</param>
    /// <param name="games">Le nombre de parties affiché.</param>
    /// <param name="percentage">Le pourcentage affiché.</param>
    [Then("le rôle {string} affiche {string} et {string}")]
    public void ThenRoleShowsText(string role, string games, string percentage)
    {
        RoleStatsRowDto row = Row(role);

        Assert.Equal(games, row.Games > 1 ? $"{row.Games} parties" : $"{row.Games} partie");
        Assert.Equal(percentage, row.Games == 0 ? "-- %" : RankParser.Percentage(row.WinRate));
    }

    /// <summary>Vérifie que la partie est comptée dans un rôle.</summary>
    /// <param name="role">Le rôle.</param>
    [Then("la partie est comptée pour le rôle {string}")]
    public void ThenGameCountsFor(string role) => Assert.Equal(1, Row(role).Games);

    /// <summary>Vérifie que la partie n'est pas comptée dans un rôle.</summary>
    /// <param name="role">Le rôle.</param>
    [Then("la partie n'est pas comptée pour le rôle {string}")]
    public void ThenGameDoesNotCountFor(string role) => Assert.Equal(0, Row(role).Games);

    /// <summary>Vérifie le type de partie sélectionné.</summary>
    /// <param name="queue">Le type attendu.</param>
    [Then("le type de partie sélectionné est {string}")]
    public void ThenSelectedQueueIs(string queue) => Assert.Equal(RankParser.MatchQueue(queue), _context.LastRoleStats.Queue);

    private void AddGames(int games, string role, int wins, string queue, int daysAgo)
    {
        for (int i = 0; i < games; i++)
        {
            _context.Riot.AddMatch(RankParser.MatchQueue(queue), _context.Time.GetUtcNow().AddDays(-daysAgo).AddMinutes(-40 * i), i < wins, role: RankParser.Role(role));
        }
    }

    private RoleStatsRowDto Row(string role) => _context.LastRoleStats.Roles.Single(r => r.RoleLabel == role);
}
