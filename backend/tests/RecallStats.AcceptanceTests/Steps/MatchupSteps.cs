using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes du matchup de la partie en cours (US-2.2), jouées sur l'API avec un faux client de jeu.</summary>
[Binding]
public class MatchupSteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public MatchupSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Historique tel que l'écran l'écrit.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <returns>« Mon historique : 5 parties, 60,0 % » ou « Premier matchup contre Zed ».</returns>
    public static string HistoryText(MatchupDto matchup)
    {
        return matchup.Games == 0
            ? $"Premier matchup contre {matchup.Opponent.Name}"
            : $"Mon historique : {matchup.Games} {(matchup.Games > 1 ? "parties" : "partie")}, {RankParser.Percentage(matchup.WinRate)}";
    }

    /// <summary>Lance une partie dans un rôle connu.</summary>
    /// <param name="riotId">Le joueur de la machine.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} joue une partie {string} avec {string} en {string}")]
    [When("{string} lance une partie {string} avec {string} en {string}")]
    public async Task WhenGameStartsInRoleAsync(string riotId, string mode, string champion, string role)
    {
        _context.Live.Game = LiveGames.Start(riotId, mode, champion, RankParser.Role(role));
        LiveGames.AddEnemies(_context.Live.Game);
        await _context.LoadLiveAsync();
    }

    /// <summary>Place un champion ennemi.</summary>
    /// <param name="champion">Le champion.</param>
    /// <param name="role">Son rôle.</param>
    [When("l'équipe ennemie joue {string} en {string}")]
    public async Task WhenEnemyPlaysAsync(string champion, string role)
    {
        LiveGames.SetEnemy(Game, champion, RankParser.Role(role));
        await _context.LoadLiveAsync();
    }

    /// <summary>Place deux champions ennemis.</summary>
    /// <param name="first">Le premier champion.</param>
    /// <param name="firstRole">Son rôle.</param>
    /// <param name="second">Le second champion.</param>
    /// <param name="secondRole">Son rôle.</param>
    [When("l'équipe ennemie joue {string} en {string} et {string} en {string}")]
    public async Task WhenEnemiesPlayAsync(string first, string firstRole, string second, string secondRole)
    {
        LiveGames.SetEnemy(Game, first, RankParser.Role(firstRole));
        LiveGames.SetEnemy(Game, second, RankParser.Role(secondRole));
        await _context.LoadLiveAsync();
    }

    /// <summary>Place un champion ennemi joué par un compte précis.</summary>
    /// <param name="champion">Le champion.</param>
    /// <param name="role">Son rôle.</param>
    /// <param name="riotId">Le compte ennemi.</param>
    [When("l'équipe ennemie joue {string} en {string} avec le compte {string}")]
    public async Task WhenEnemyPlaysWithAccountAsync(string champion, string role, string riotId)
    {
        LiveGames.SetEnemy(Game, champion, RankParser.Role(role), riotId);
        await _context.LoadLiveAsync();
    }

    /// <summary>Le jeu n'annonce pas les rôles ennemis.</summary>
    [Given("les rôles de l'équipe ennemie sont inconnus")]
    public void GivenEnemyRolesAreUnknown()
    {
        foreach (LiveClientPlayerDto enemy in Game.Players.Where(p => p.Team == LiveGames.EnemyTeam))
        {
            enemy.Role = null;
        }
    }

    /// <summary>L'application propose déjà les cinq ennemis, faute de connaître leurs rôles.</summary>
    [Given("les 5 champions ennemis sont proposés comme adversaire")]
    public async Task GivenEnemiesAreOfferedAsync()
    {
        GivenEnemyRolesAreUnknown();
        await _context.LoadLiveAsync();
        ThenEnemiesAreOffered();
    }

    /// <summary>Une partie est en cours sur un matchup donné.</summary>
    /// <param name="matchup">Le matchup, ex. « Ahri vs Zed ».</param>
    [Given("le matchup affiché est {string}")]
    public async Task GivenMatchupIsAsync(string matchup)
    {
        string[] champions = matchup.Split(" vs ");
        await WhenGameStartsInRoleAsync("Zephyr#EUW", "Solo/Duo", champions[0], "Mid");
        await WhenEnemyPlaysAsync(champions[1], "Mid");
        ThenMatchupIs(matchup);
    }

    /// <summary>Choisit ou corrige l'adversaire.</summary>
    /// <param name="champion">Le champion ennemi.</param>
    [When("je choisis {string} comme adversaire")]
    public async Task WhenIChooseOpponentAsync(string champion)
    {
        HttpResponseMessage response = await _context.Client.PutAsJsonAsync("/api/live-game/opponent", new ChooseOpponentRequestDto { ChampionId = champion });
        response.EnsureSuccessStatusCode();
        await _context.LoadLiveAsync();
    }

    /// <summary>Joue des parties sur un matchup, réparties entre les files, et les synchronise.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="wins">Nombre de victoires.</param>
    [Given("{string} a joué {int} parties avec {string} contre {string} en {string}, dont {int} victoires, toutes files confondues")]
    public async Task GivenMatchupHistoryAsync(string riotId, int games, string champion, string opponent, string role, int wins)
    {
        MatchQueue[] queues = Enum.GetValues<MatchQueue>();
        for (int i = 0; i < games; i++)
        {
            _context.Riot.AddMatch(queues[i % queues.Length], _context.Time.GetUtcNow().AddDays(-1 - i), i < wins, champion, opponent, RankParser.Role(role));
        }

        // L'API ne redemande que les parties récentes : relancée, elle relit toute la saison, y compris les parties ajoutées dans le passé.
        _context.Restart();
        await _context.SyncMatchesAsync();
    }

    /// <summary>Aucune partie sur ce matchup : rien à déclarer chez le faux Riot.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} n'a jamais joué {string} contre {string} en {string}")]
    public void GivenMatchupNeverPlayed(string riotId, string champion, string opponent, string role)
    {
    }

    /// <summary>Vérifie le matchup affiché.</summary>
    /// <param name="matchup">Le matchup attendu.</param>
    [Then("le matchup affiché est {string}")]
    public void ThenMatchupIs(string matchup)
    {
        MatchupDto? displayed = _context.LastLive.Matchup;

        Assert.Equal(matchup, $"{displayed?.Champion.Name} vs {displayed?.Opponent.Name}");
    }

    /// <summary>Vérifie qu'un champion ne fait pas partie du matchup.</summary>
    /// <param name="champion">Le champion.</param>
    [Then("{string} n'est pas affiché dans le matchup")]
    public void ThenChampionIsNotInMatchup(string champion) => Assert.NotEqual(champion, _context.LastLive.Matchup?.Opponent.Name);

    /// <summary>Vérifie que les cinq ennemis sont proposés, sans adversaire désigné.</summary>
    [Then("les 5 champions ennemis sont proposés comme adversaire")]
    public void ThenEnemiesAreOffered()
    {
        Assert.Null(_context.LastLive.Matchup);
        Assert.Equal(5, _context.LastLive.Enemies.Count);
    }

    /// <summary>Vérifie qu'un Riot ID n'est jamais envoyé à l'écran.</summary>
    /// <param name="riotId">Le Riot ID.</param>
    [Then("{string} n'est affiché nulle part")]
    public void ThenRiotIdIsNowhere(string riotId) => Assert.DoesNotContain(riotId.Split('#')[0], _context.LastLiveJson);

    private LiveClientGameDto Game => _context.Live.Game ?? throw new InvalidOperationException("Aucune partie en cours.");
}
