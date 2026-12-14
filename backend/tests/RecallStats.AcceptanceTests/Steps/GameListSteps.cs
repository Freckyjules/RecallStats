using System.Globalization;
using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la liste des parties (US-1.7), jouées sur l'API.</summary>
[Binding]
public class GameListSteps
{
    private readonly ScenarioContextApi _context;
    private GameListDto? _list;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public GameListSteps(ScenarioContextApi context)
    {
        _context = context;
        _list = null;
    }

    private GameListDto List => _list ?? throw new InvalidOperationException("La liste des parties n'a pas été ouverte.");

    /// <summary>Prend le premier relevé de rang, avant toute partie.</summary>
    [Given("mon rang est déjà relevé")]
    public async Task GivenRankIsRecordedAsync() => await _context.SurveyRanksAsync();

    /// <summary>Joue une partie décrite ligne par ligne.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="table">La partie, une propriété par ligne.</param>
    [Given("{string} a joué cette partie :")]
    public void GivenGame(string riotId, DataTable table)
    {
        Dictionary<string, string> game = Read(table);
        int[] score = game["score"].Split(" / ").Select(int.Parse).ToArray();
        int[] duration = game["durée"].Replace(" min", string.Empty).Replace(" s", string.Empty).Split(' ').Select(int.Parse).ToArray();
        MatchDetails details = new MatchDetails
        {
            Kills = score[0],
            Deaths = score[1],
            Assists = score[2],
            CreepScore = int.Parse(game["CS"], CultureInfo.InvariantCulture),
            KillParticipation = int.Parse(game["part de kills"], CultureInfo.InvariantCulture),
            DurationSeconds = (duration[0] * 60) + duration[1],
            ItemIds = game["objets"].Split(", ").Select(FakeItemCatalog.IdOf).ToList(),
            KeystoneId = FakeLoadoutCatalog.RuneOf(game["rune"]),
            SummonerSpellIds = game["sorts"].Split(", ").Select(FakeLoadoutCatalog.SpellOf).ToList(),
            BlueTeam = game["équipe bleue"].Split(", ").ToList(),
            RedTeam = game["équipe rouge"].Split(", ").ToList()
        };
        Play(RankParser.MatchQueue(game["mode"]), game["résultat"] == "Victoire", details, champion: game["champion"]);
    }

    /// <summary>Joue une partie classée, et laisse l'application relever le nouveau rang.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">La file.</param>
    /// <param name="result">« Victoire » ou « Défaite ».</param>
    /// <param name="rank">Le rang après la partie.</param>
    /// <param name="leaguePoints">Les LP après la partie.</param>
    [When("{string} termine une partie {string} par une {string} et passe {string} avec {int} LP")]
    public async Task WhenGameEndsAsync(string riotId, string queue, string result, string rank, int leaguePoints)
    {
        PlayRanked(queue, result == "Victoire");
        SetRank(queue, rank, leaguePoints);
        await _context.SurveyRanksAsync();
    }

    /// <summary>Gagne une partie.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a gagné une partie {string}")]
    public void GivenWonGame(string riotId, string queue) => Play(RankParser.MatchQueue(queue), true, new MatchDetails());

    /// <summary>Joue une partie annulée en remake.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a joué une partie {string} annulée en remake")]
    public void GivenRemake(string riotId, string queue) => Play(RankParser.MatchQueue(queue), false, new MatchDetails(), isRemake: true);

    /// <summary>Joue plusieurs parties classées avant que le rang soit relevé.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="count">Le nombre de parties.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} a enchaîné {int} parties {string} sans que son rang soit relevé entre les deux")]
    public async Task GivenGamesWithoutSurveyAsync(string riotId, int count, string queue)
    {
        for (int i = 0; i < count; i++)
        {
            PlayRanked(queue, true);
        }

        SetRank(queue, "Or I", 30);
        await _context.SurveyRanksAsync();
    }

    /// <summary>Joue plusieurs parties d'un même type.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="count">Le nombre de parties.</param>
    /// <param name="queue">Le type de partie.</param>
    [Given("{string} a joué {int} parties {string}")]
    public void GivenGames(string riotId, int count, string queue)
    {
        for (int i = 0; i < count; i++)
        {
            Play(RankParser.MatchQueue(queue), true, new MatchDetails());
        }
    }

    /// <summary>Joue une partie de chaque type, l'une après l'autre.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="first">Première partie.</param>
    /// <param name="second">Deuxième partie.</param>
    /// <param name="third">Troisième partie.</param>
    [Given("{string} a joué une partie {string}, une {string} et une {string}")]
    public void GivenOneGamePerQueue(string riotId, string first, string second, string third)
    {
        foreach (string queue in new[] { first, second, third })
        {
            Play(RankParser.MatchQueue(queue), true, new MatchDetails());
        }
    }

    /// <summary>Aucune partie : rien à déclarer chez le faux Riot.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    [Given("{string} n'a joué aucune partie")]
    public void GivenNoGame(string riotId)
    {
    }

    /// <summary>Une partie a été lue par une version qui ne gardait pas le détail.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    [Given("une partie de {string} a été enregistrée sans son détail")]
    public async Task GivenGameWithoutDetailsAsync(string riotId)
    {
        string matchId = Play(MatchQueue.Normal, true, null);
        await _context.SyncMatchesAsync();
        _context.Riot.SetDetails(matchId, new MatchDetails { Kills = 3, DurationSeconds = 1500 });
    }

    /// <summary>Ouvre la liste, tous types confondus.</summary>
    [When("j'ouvre la liste de mes parties")]
    public async Task WhenIOpenListAsync() => await WhenIOpenFilteredListAsync("Toutes");

    /// <summary>Ouvre la liste sur un type de partie.</summary>
    /// <param name="filter">Le filtre choisi.</param>
    [When("j'ouvre la liste de mes parties en {string}")]
    public async Task WhenIOpenFilteredListAsync(string filter)
    {
        if (!_context.Riot.IsUnavailable)
        {
            await _context.SyncMatchesAsync();
        }

        await LoadAsync(filter == "Toutes" ? string.Empty : $"?queue={RankParser.MatchQueue(filter)}");
    }

    /// <summary>Demande 10 parties de plus.</summary>
    [When("je demande les parties suivantes")]
    public async Task WhenIAskForMoreAsync() => await LoadAsync($"?count={List.Games.Count + GameListQueryDto.DefaultCount}");

    /// <summary>Vérifie une partie, ligne par ligne.</summary>
    /// <param name="number">Sa place dans la liste.</param>
    /// <param name="table">Les valeurs attendues.</param>
    [Then("la partie n° {int} affiche :")]
    public void ThenGameShows(int number, DataTable table)
    {
        GameDto game = List.Games[number - 1];
        GameDetailsDto details = Assert.IsType<GameDetailsDto>(game.Details);
        Dictionary<string, string> actual = new Dictionary<string, string>
        {
            { "mode", game.QueueLabel },
            { "résultat", Result(game) },
            { "champion", game.Champion.Name },
            { "score", $"{details.Kills} / {details.Deaths} / {details.Assists}" },
            { "CS", $"{details.CreepScore}" },
            { "part de kills", $"{details.KillParticipation}" },
            { "objets", string.Join(", ", details.Items.Select(i => i.Name)) },
            { "rune", details.Keystone?.Name ?? string.Empty },
            { "sorts", string.Join(", ", details.SummonerSpells.Select(s => s.Name)) },
            { "durée", $"{details.DurationSeconds / 60} min {details.DurationSeconds % 60} s" },
            { "équipe bleue", string.Join(", ", details.BlueTeam.Select(c => c.Name)) },
            { "équipe rouge", string.Join(", ", details.RedTeam.Select(c => c.Name)) }
        };

        Assert.Equal(Read(table), actual);
    }

    /// <summary>Vérifie la ligne de LP, écrite comme à l'écran.</summary>
    /// <param name="number">La place de la partie.</param>
    /// <param name="text">Le texte attendu.</param>
    [Then("la partie n° {int} affiche les LP {string}")]
    public void ThenLeaguePointsAre(int number, string text)
    {
        GameDto game = List.Games[number - 1];

        Assert.True(game.HasLeaguePoints);
        Assert.Equal(text, game.LeaguePointsChange is int change ? $"{(change > 0 ? "+" : string.Empty)}{change} LP" : "LP inconnus");
    }

    /// <summary>Vérifie l'absence de ligne de LP.</summary>
    /// <param name="number">La place de la partie.</param>
    [Then("la partie n° {int} n'a pas de ligne de LP")]
    public void ThenNoLeaguePoints(int number) => Assert.False(List.Games[number - 1].HasLeaguePoints);

    /// <summary>Vérifie le résultat d'une partie.</summary>
    /// <param name="number">La place de la partie.</param>
    /// <param name="result">Le résultat attendu.</param>
    [Then("la partie n° {int} affiche le résultat {string}")]
    public void ThenResultIs(int number, string result) => Assert.Equal(result, Result(List.Games[number - 1]));

    /// <summary>Vérifie que le détail a été complété.</summary>
    /// <param name="number">La place de la partie.</param>
    [Then("la partie n° {int} affiche son détail")]
    public void ThenDetailsAreShown(int number)
    {
        Assert.Equal((3, 1500), (List.Games[number - 1].Details?.Kills, List.Games[number - 1].Details?.DurationSeconds));
        Assert.False(List.HasMissingDetails);
    }

    /// <summary>Vérifie que la liste signale les détails manquants.</summary>
    [Then("la liste dit que des détails manquent")]
    public void ThenDetailsAreMissing() => Assert.True(List.HasMissingDetails);

    /// <summary>Vérifie le nombre de parties et leur ordre.</summary>
    /// <param name="count">Le nombre attendu.</param>
    [Then("{int} parties sont listées, de la plus récente à la plus ancienne")]
    public void ThenGamesAreListed(int count)
    {
        Assert.Equal(count, List.Games.Count);
        Assert.Equal(List.Games.OrderByDescending(g => g.GameEndAt).Select(g => g.MatchId), List.Games.Select(g => g.MatchId));
    }

    /// <summary>Vérifie qu'il reste des parties à montrer.</summary>
    [Then("je peux en voir plus")]
    public void ThenThereIsMore() => Assert.True(List.HasMore);

    /// <summary>Vérifie que tout est montré.</summary>
    [Then("je ne peux pas en voir plus")]
    public void ThenThereIsNoMore() => Assert.False(List.HasMore);

    /// <summary>Vérifie les types des parties listées.</summary>
    /// <param name="queues">Les types attendus, dans l'ordre.</param>
    [Then("les modes des parties listées sont {string}")]
    public void ThenQueuesAre(string queues) => Assert.Equal(queues, string.Join(", ", List.Games.Select(g => g.QueueLabel)));

    private static string Result(GameDto game) => game.IsRemake ? "Remake" : game.Win ? "Victoire" : "Défaite";

    // Reqnroll prend la première ligne pour un entête : ici, c'est une propriété comme les autres.
    private static Dictionary<string, string> Read(DataTable table)
    {
        string[] header = table.Header.ToArray();
        Dictionary<string, string> values = table.Rows.ToDictionary(r => r[0], r => r[1]);
        values[header[0]] = header[1];
        return values;
    }

    private async Task LoadAsync(string query) => _list = await _context.Client.GetFromJsonAsync<GameListDto>($"/api/games{query}", ScenarioContextApi.JsonOptions);

    private void SetRank(string queue, string rank, int leaguePoints)
    {
        (string tier, string division) = RankParser.Rank(rank);
        _context.Riot.SetRank(RankParser.Queue(queue), tier, division, leaguePoints);
    }

    private void PlayRanked(string queue, bool win)
    {
        _context.Time.Advance(TimeSpan.FromMinutes(30));
        _context.Riot.PlayGame(RankParser.Queue(queue), _context.Time.GetUtcNow(), win, "Ahri");
    }

    private string Play(MatchQueue queue, bool win, MatchDetails? details, string champion = "Ahri", bool isRemake = false)
    {
        _context.Time.Advance(TimeSpan.FromMinutes(30));
        string matchId = _context.Riot.AddMatch(queue, _context.Time.GetUtcNow().AddMinutes(-1), win, champion, isRemake: isRemake);
        if (details is not null)
        {
            _context.Riot.SetDetails(matchId, details);
        }

        return matchId;
    }
}
