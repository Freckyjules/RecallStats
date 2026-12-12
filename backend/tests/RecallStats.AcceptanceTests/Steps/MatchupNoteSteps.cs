using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.MatchupNotes;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes des notes de matchup (US-3.1), jouées sur l'API.</summary>
/// <remarks>Les notes d'un scénario sont écrites comme le ferait le joueur : la partie est jouée, synchronisée, puis notée.</remarks>
[Binding]
public class MatchupNoteSteps
{
    private const string NotesUrl = "/api/matchup-notes";
    private const string DefaultMatchup = "Ahri vs Zed";
    private const string DefaultRole = "Mid";

    private readonly ScenarioContextApi _context;
    private readonly NotesState _state;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="state">Les notes du scénario, injectées par Reqnroll.</param>
    public MatchupNoteSteps(ScenarioContextApi context, NotesState state)
    {
        _context = context;
        _state = state;
    }

    /// <summary>Joue puis perd une partie un jour donné ; l'application voit sa fin.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} vient de perdre une partie {string} le {word} avec {string} contre {string} en {string}")]
    public async Task GivenGameJustLostAsync(string riotId, string mode, string date, string champion, string opponent, string role)
    {
        _context.AdvanceTo(Noon(date));
        await PlayLiveGameAsync(riotId, mode, champion, opponent, role, false);
    }

    /// <summary>Joue une partie jusqu'à sa fin ; l'application la voit.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} vient de terminer une partie {string} avec {string} contre {string} en {string}")]
    public async Task GivenGameJustEndedAsync(string riotId, string mode, string champion, string opponent, string role)
    {
        await PlayLiveGameAsync(riotId, mode, champion, opponent, role, true);
    }

    /// <summary>La proposition de note est à l'écran.</summary>
    [Given("la proposition de note est affichée")]
    public async Task GivenNoteIsProposedAsync() => await PlayLiveGameAsync("Zephyr#EUW", "Solo/Duo", "Ahri", "Zed", DefaultRole, true);

    /// <summary>Une partie a été jouée un autre jour, application fermée.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} a joué une partie {string} le {word} avec {string} contre {string} en {string}")]
    public async Task GivenPastGameAsync(string riotId, string mode, string date, string champion, string opponent, string role)
    {
        await PlayPastGameAsync(Noon(date), true, champion, opponent, role);
    }

    /// <summary>La partie n'a pas de note.</summary>
    [Given("aucune note n'a été écrite sur cette partie")]
    public async Task GivenGameHasNoNoteAsync() => Assert.Null((await RecentGamesAsync())[0].Note);

    /// <summary>Écrit des notes datées, chacune sur sa partie.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="matchup">Le matchup, ex. « Ahri vs Zed ».</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="table">Colonnes date, résultat, note.</param>
    [Given("les notes suivantes existent pour {string} sur le matchup {string} en {string} :")]
    public async Task GivenNotesExistAsync(string riotId, string matchup, string role, Table table)
    {
        foreach (DataTableRow row in table.Rows)
        {
            if (row["résultat"] == "Note libre")
            {
                _context.AdvanceTo(Noon(row["date"]));
                await WriteFreeNoteAsync(matchup, role, row["note"]);
                continue;
            }

            await WritePastNoteAsync(Noon(row["date"]), row["résultat"] == "Victoire", matchup, role, row["note"]);
        }
    }

    /// <summary>Écrit une note sur une partie jouée aujourd'hui.</summary>
    /// <param name="text">Le texte.</param>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("une note {string} existe pour {string} sur le matchup {string} en {string}")]
    public async Task GivenNoteExistsAsync(string text, string riotId, string matchup, string role)
    {
        await WritePastNoteAsync(_context.Time.GetUtcNow().AddHours(1), true, matchup, role, text);
    }

    /// <summary>Écrit une note sur une partie perdue un jour donné.</summary>
    /// <param name="text">Le texte.</param>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="date">Le jour, JJ/MM/AAAA.</param>
    [Given("une note {string} existe pour {string} sur le matchup {string} en {string}, écrite le {word} après une défaite")]
    public async Task GivenNoteAfterDefeatAsync(string text, string riotId, string matchup, string role, string date)
    {
        await WritePastNoteAsync(Noon(date), false, matchup, role, text);
    }

    /// <summary>Écrit plusieurs notes sur un matchup.</summary>
    /// <param name="count">Nombre de notes.</param>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{int} notes existent pour {string} sur le matchup {string} en {string}")]
    public async Task GivenSeveralNotesAsync(int count, string riotId, string matchup, string role)
    {
        for (int i = 1; i <= count; i++)
        {
            await GivenNoteExistsAsync($"Note {i}", riotId, matchup, role);
        }
    }

    /// <summary>Le matchup n'a aucune note.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Given("aucune note n'existe pour {string} sur le matchup {string} en {string}")]
    public async Task GivenNoNoteAsync(string riotId, string matchup, string role) => Assert.Empty(await NotesAsync(matchup, role));

    /// <summary>Change de compte suivi.</summary>
    /// <param name="riotId">Le nouveau compte.</param>
    /// <param name="region">Son serveur.</param>
    [Given("le compte suivi devient {string} sur le serveur {string}")]
    public async Task GivenTrackedAccountBecomesAsync(string riotId, string region)
    {
        _context.Riot.AddPlayer(riotId, region);
        HttpResponseMessage response = await _context.Client.PutAsJsonAsync("/api/tracked-account", new TrackAccountRequestDto { RiotId = riotId, Region = region });
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Change de compte, puis revient au premier.</summary>
    /// <param name="riotId">Le compte retrouvé.</param>
    /// <param name="other">Le compte suivi entre-temps.</param>
    [Given("le compte suivi est redevenu {string} après avoir suivi {string}")]
    public async Task GivenTrackedAccountIsBackAsync(string riotId, string other)
    {
        await GivenTrackedAccountBecomesAsync(other, "EUW");
        await GivenTrackedAccountBecomesAsync(riotId, "EUW");
    }

    /// <summary>Une note existe et sa suppression vient d'être demandée.</summary>
    /// <param name="text">Le texte de la note.</param>
    [Given("la suppression de la note {string} est demandée")]
    public async Task GivenDeletionIsAskedAsync(string text)
    {
        await GivenNoteExistsAsync(text, "Zephyr#EUW", DefaultMatchup, DefaultRole);
        await WhenIAskDeletionAsync();
    }

    /// <summary>Écrit la note de la partie qui vient de se terminer.</summary>
    /// <param name="text">Le texte.</param>
    [When("j'écris la note {string} et que je la valide")]
    public async Task WhenIWriteNoteAsync(string text) => await WriteAsync(Prompted(), text);

    /// <summary>Valide la note sans texte.</summary>
    [When("je valide la note sans rien écrire")]
    public async Task WhenIWriteNothingAsync() => await WriteAsync(Prompted(), string.Empty);

    /// <summary>Écrit une note d'une longueur donnée.</summary>
    /// <param name="length">Nombre de caractères tapés.</param>
    [When("j'écris une note de {int} caractères")]
    [When("j'essaie d'écrire une note de {int} caractères")]
    public async Task WhenIWriteLongNoteAsync(int length) => await WriteAsync(Prompted(), new string('a', length));

    /// <summary>Écarte la proposition de note.</summary>
    [When("j'appuie sur \"Ignorer\"")]
    public async Task WhenIIgnorePromptAsync()
    {
        (await _context.Client.DeleteAsync("/api/live-game/note-prompt")).EnsureSuccessStatusCode();
        await _context.LoadLiveAsync();
        Assert.Null(_context.LastLive.NotePrompt);
    }

    /// <summary>Écrit une note depuis la liste des dernières parties.</summary>
    /// <param name="text">Le texte.</param>
    [When("j'écris la note {string} sur cette partie depuis la liste de mes dernières parties")]
    public async Task WhenIWriteNoteFromListAsync(string text) => await WriteAsync((await RecentGamesAsync())[0], text);

    /// <summary>Ouvre les notes d'un matchup.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [When("j'ouvre les notes du matchup {string} en {string}")]
    public async Task WhenIOpenNotesAsync(string matchup, string role) => _state.Displayed = await NotesAsync(matchup, role);

    /// <summary>Affiche toutes les notes du matchup de la partie en cours.</summary>
    [When("j'appuie sur \"Voir toutes les notes\"")]
    public async Task WhenIShowAllNotesAsync()
    {
        MatchupDto matchup = _context.LastLive.Matchup ?? throw new InvalidOperationException("Aucun matchup en cours.");
        _state.Displayed = await NotesAsync($"{matchup.Champion.Id} vs {matchup.Opponent.Id}", matchup.RoleLabel);
    }

    /// <summary>Remplace le texte de la dernière note écrite.</summary>
    /// <param name="text">Le nouveau texte.</param>
    [When("je remplace cette note par {string}")]
    public async Task WhenIEditNoteAsync(string text)
    {
        HttpResponseMessage response = await _context.Client.PutAsJsonAsync($"{NotesUrl}/{_state.LastNoteId}", new EditNoteRequestDto { Text = text });
        response.EnsureSuccessStatusCode();
        await RefreshAsync();
    }

    /// <summary>Demande la suppression de la dernière note écrite, sans la confirmer.</summary>
    [When("je demande la suppression de cette note")]
    public async Task WhenIAskDeletionAsync() => _context.LastResponse = await _context.Client.DeleteAsync($"{NotesUrl}/{_state.LastNoteId}");

    /// <summary>Confirme la suppression.</summary>
    [When("je confirme la suppression")]
    public async Task WhenIConfirmDeletionAsync()
    {
        (await _context.Client.DeleteAsync($"{NotesUrl}/{_state.LastNoteId}?confirmed=true")).EnsureSuccessStatusCode();
        await RefreshAsync();
    }

    /// <summary>Renonce à la suppression : plus rien n'est demandé à l'API.</summary>
    [When("j'annule la suppression")]
    public async Task WhenICancelDeletionAsync() => await RefreshAsync();

    /// <summary>Vérifie qu'une note est enregistrée sur un matchup.</summary>
    /// <param name="text">Le texte.</param>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Then("la note {string} est enregistrée pour le matchup {string} en {string}")]
    public async Task ThenNoteIsStoredAsync(string text, string matchup, string role) => Assert.Contains(await NotesAsync(matchup, role), n => n.Text == text);

    /// <summary>Vérifie qu'un matchup n'a aucune note.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    [Then("aucune note n'est enregistrée pour le matchup {string} en {string}")]
    public async Task ThenNoNoteIsStoredAsync(string matchup, string role) => Assert.Empty(await NotesAsync(matchup, role));

    /// <summary>Vérifie qu'aucune note n'est proposée.</summary>
    [Then("l'application ne propose pas d'écrire une note")]
    public void ThenNoteIsNotProposed() => Assert.Null(_context.LastLive.NotePrompt);

    /// <summary>Vérifie le compteur de caractères.</summary>
    /// <param name="counter">Le compteur attendu, ex. « 120 / 500 ».</param>
    [Then("le compteur affiche {string}")]
    public void ThenCounterShows(string counter) => Assert.Equal(counter, $"{_state.LastText.Length} / {NoteTexts.MaxLength}");

    /// <summary>Vérifie la longueur de la note gardée.</summary>
    /// <param name="length">Nombre de caractères attendu.</param>
    [Then("la note contient {int} caractères")]
    public void ThenNoteHasLength(int length) => Assert.Equal(length, _state.LastText.Length);

    /// <summary>Vérifie les notes affichées, dans l'ordre.</summary>
    /// <param name="table">Colonne note, et colonne entête si elle est donnée.</param>
    [Then("les notes sont affichées dans cet ordre :")]
    public void ThenNotesAreOrdered(Table table)
    {
        Assert.Equal(table.Rows.Select(r => r["note"]), _state.Displayed.Select(n => n.Text));
        if (table.ContainsColumn("entête"))
        {
            Assert.Equal(table.Rows.Select(r => r["entête"]), _state.Displayed.Select(n => n.Heading));
        }
    }

    /// <summary>Vérifie qu'une note est à l'écran.</summary>
    /// <param name="text">Le texte.</param>
    [Then("la note {string} est affichée")]
    public void ThenNoteIsDisplayed(string text) => _state.Focused = Assert.Single(_state.Displayed, n => n.Text == text);

    /// <summary>Vérifie l'entête de la note dont on vient de parler.</summary>
    /// <param name="heading">L'entête attendu, ex. « 11/12/2026 · Défaite ».</param>
    [Then("la note est précédée de {string}")]
    public void ThenNoteHasHeading(string heading) => Assert.Equal(heading, _state.Focused?.Heading);

    /// <summary>Vérifie qu'une note n'est pas à l'écran.</summary>
    /// <param name="text">Le texte.</param>
    [Then("la note {string} n'est pas affichée")]
    [Then("la note {string} n'est plus affichée")]
    public void ThenNoteIsNotDisplayed(string text) => Assert.DoesNotContain(_state.Displayed, n => n.Text == text);

    /// <summary>Écrit une note libre, datée du moment présent.</summary>
    /// <param name="matchup">Le matchup.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="text">Le texte.</param>
    public async Task WriteFreeNoteAsync(string matchup, string role, string text)
    {
        string[] champions = matchup.Split(" vs ");
        AddFreeNoteRequestDto request = new AddFreeNoteRequestDto { ChampionId = champions[0], OpponentId = champions[1], Role = RankParser.Role(role), Text = text };
        _context.LastResponse = await _context.Client.PostAsJsonAsync($"{NotesUrl}/free", request, ScenarioContextApi.JsonOptions);
        await RememberAsync();
        _state.LastMatchup = matchup;
        _state.LastRole = role;
    }

    private async Task PlayLiveGameAsync(string riotId, string mode, string champion, string opponent, string role, bool win)
    {
        _context.Live.Game = LiveGames.Start(riotId, mode, champion, RankParser.Role(role));
        LiveGames.AddEnemies(_context.Live.Game);
        LiveGames.SetEnemy(_context.Live.Game, opponent, RankParser.Role(role));
        await _context.LoadLiveAsync();
        _context.Live.Game = null;
        _context.Time.Advance(TimeSpan.FromMinutes(30));
        _context.Riot.AddMatch(RankParser.MatchQueue(mode), _context.Time.GetUtcNow().AddMinutes(-1), win, champion, opponent, RankParser.Role(role));
        await _context.SyncMatchesAsync();
        await _context.LoadLiveAsync();
    }

    private async Task PlayPastGameAsync(DateTimeOffset playedAt, bool win, string champion, string opponent, string role)
    {
        _context.AdvanceTo(playedAt);
        _context.Riot.AddMatch(MatchQueue.SoloDuo, playedAt.AddMinutes(-2), win, champion, opponent, RankParser.Role(role));
        await _context.SyncMatchesAsync();
    }

    private async Task WritePastNoteAsync(DateTimeOffset playedAt, bool win, string matchup, string role, string text)
    {
        string[] champions = matchup.Split(" vs ");
        await PlayPastGameAsync(playedAt, win, champions[0], champions[1], role);
        await WriteAsync((await RecentGamesAsync())[0], text);
        _state.LastMatchup = matchup;
        _state.LastRole = role;
    }

    private async Task WriteAsync(RecentGameDto game, string text)
    {
        AddMatchNoteRequestDto request = new AddMatchNoteRequestDto { MatchId = game.MatchId, OpponentId = game.Opponent.Id, Text = text };
        _context.LastResponse = await _context.Client.PostAsJsonAsync(NotesUrl, request);
        await RememberAsync();
    }

    private async Task RememberAsync()
    {
        if (_context.LastResponse.IsSuccessStatusCode)
        {
            MatchupNoteDto note = await _context.ReadLastAsync<MatchupNoteDto>();
            _state.LastNoteId = note.Id;
            _state.LastText = note.Text;
        }
    }

    private RecentGameDto Prompted()
    {
        return _context.LastLive.NotePrompt?.Game ?? throw new InvalidOperationException("Aucune note n'est proposée sur une partie publiée.");
    }

    private async Task<List<RecentGameDto>> RecentGamesAsync()
    {
        return await _context.Client.GetFromJsonAsync<List<RecentGameDto>>($"{NotesUrl}/recent-games", ScenarioContextApi.JsonOptions) ?? new List<RecentGameDto>();
    }

    private async Task RefreshAsync() => _state.Displayed = await NotesAsync(_state.LastMatchup, _state.LastRole);

    private async Task<List<MatchupNoteDto>> NotesAsync(string matchup, string role)
    {
        string[] champions = matchup.Split(" vs ");
        string url = $"{NotesUrl}?championId={champions[0]}&opponentId={champions[1]}&role={RankParser.Role(role)}";
        return await _context.Client.GetFromJsonAsync<List<MatchupNoteDto>>(url, ScenarioContextApi.JsonOptions) ?? new List<MatchupNoteDto>();
    }

    private static DateTimeOffset Noon(string date) => new DateTimeOffset(RankParser.Date(date).ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
}
