using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la page d'un matchup hors partie (US-3.3), jouées sur l'API.</summary>
[Binding]
public class MatchupPageSteps
{
    private readonly ScenarioContextApi _context;
    private readonly NotesState _state;
    private readonly MatchupNoteSteps _noteSteps;
    private List<ChampionDto> _foundChampions;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="state">Les notes du scénario, injectées par Reqnroll.</param>
    /// <param name="noteSteps">Les étapes des notes, pour lire celles du matchup.</param>
    public MatchupPageSteps(ScenarioContextApi context, NotesState state, MatchupNoteSteps noteSteps)
    {
        _context = context;
        _state = state;
        _noteSteps = noteSteps;
        _foundChampions = new List<ChampionDto>();
    }

    /// <summary>Place le scénario à une date.</summary>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    [Given("nous sommes le {word}")]
    public void GivenTodayIs(string date) => _context.AdvanceTo(new DateTimeOffset(RankParser.Date(date).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero));

    /// <summary>Une note libre existe sur un matchup.</summary>
    /// <param name="text">Le texte.</param>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("une note libre {string} existe pour {string} sur le matchup {string} en {string}")]
    public async Task GivenFreeNoteExistsAsync(string text, string riotId, string matchup, string role)
    {
        await _noteSteps.WriteFreeNoteAsync(matchup, role, text);
        Assert.True(_context.LastResponse.IsSuccessStatusCode);
    }

    /// <summary>La suppression de la dernière note est demandée, page du matchup ouverte.</summary>
    [Given("la suppression de cette note est demandée depuis la page du matchup")]
    public async Task GivenDeletionIsAskedFromPageAsync()
    {
        await OpenAsync(_state.LastMatchup, _state.LastRole);
        Assert.Contains(_state.Displayed, n => n.Id == _state.LastNoteId);
        await _noteSteps.WhenIAskDeletionAsync();
    }

    /// <summary>La page d'un matchup est ouverte.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("la page du matchup {string} en {string} est affichée")]
    public async Task GivenPageIsOpenAsync(string matchup, string role) => await OpenAsync(matchup, role);

    /// <summary>Choisit un matchup dans la page « Préparer un matchup ».</summary>
    /// <param name="champion">Mon champion.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    [When("je choisis le matchup {string} contre {string} en {string} depuis la page de préparation")]
    public async Task WhenIChooseMatchupAsync(string champion, string opponent, string role) => await OpenAsync($"{champion} vs {opponent}", role);

    /// <summary>Tape dans la recherche de champion.</summary>
    /// <param name="text">Le texte tapé.</param>
    [When("je tape {string} dans la recherche de champion")]
    public async Task WhenISearchChampionAsync(string text)
    {
        _foundChampions = await _context.Client.GetFromJsonAsync<List<ChampionDto>>($"/api/matchups/champions?search={text}", ScenarioContextApi.JsonOptions) ?? new List<ChampionDto>();
    }

    /// <summary>Ajoute une note libre sur le matchup ouvert.</summary>
    /// <param name="text">Le texte.</param>
    [When("j'ajoute la note libre {string}")]
    public async Task WhenIAddFreeNoteAsync(string text)
    {
        await _noteSteps.WriteFreeNoteAsync(_state.LastMatchup, _state.LastRole, text);
        await OpenAsync(_state.LastMatchup, _state.LastRole);
        _state.Focused = Assert.Single(_state.Displayed, n => n.Text == text);
    }

    /// <summary>Valide une note libre sans texte.</summary>
    [When("j'ajoute une note libre sans rien écrire")]
    public async Task WhenIAddEmptyFreeNoteAsync() => await _noteSteps.WriteFreeNoteAsync(_state.LastMatchup, _state.LastRole, string.Empty);

    /// <summary>Écrit une note libre d'une longueur donnée.</summary>
    /// <param name="length">Nombre de caractères tapés.</param>
    [When("j'essaie d'écrire une note libre de {int} caractères")]
    public async Task WhenIWriteLongFreeNoteAsync(int length) => await _noteSteps.WriteFreeNoteAsync(_state.LastMatchup, _state.LastRole, new string('a', length));

    /// <summary>Vérifie la page ouverte.</summary>
    /// <param name="matchup">Le matchup attendu.</param>
    /// <param name="role">Le rôle attendu.</param>
    [Then("la page du matchup {string} en {string} est affichée")]
    public void ThenPageIsOpen(string matchup, string role)
    {
        MatchupDto? page = _context.MatchupPage;

        Assert.Equal(matchup, $"{page?.Champion.Name} vs {page?.Opponent.Name}");
        Assert.Equal(role, page?.RoleLabel);
    }

    /// <summary>Vérifie qu'un champion est proposé en premier.</summary>
    /// <param name="champion">Le nom attendu.</param>
    [Then("{string} est proposé")]
    public void ThenChampionIsOffered(string champion) => Assert.Equal(champion, _foundChampions[0].Name);

    private async Task OpenAsync(string matchup, string role)
    {
        string[] champions = matchup.Split(" vs ");
        string url = $"/api/matchups?championId={champions[0]}&opponentId={champions[1]}&role={RankParser.Role(role)}";
        _context.MatchupPage = await _context.Client.GetFromJsonAsync<MatchupDto>(url, ScenarioContextApi.JsonOptions);
        await _context.LoadTopItemsAsync(champions[0], champions[1], RankParser.Role(role));
        await _noteSteps.WhenIOpenNotesAsync(matchup, role);
        _state.LastMatchup = matchup;
        _state.LastRole = role;
    }
}
