using System.Text.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes des notes affichées pendant la partie (US-3.2), jouées sur l'API.</summary>
[Binding]
public class LiveNoteSteps
{
    /// <summary>Message affiché quand le matchup n'a pas de note.</summary>
    public const string NoNoteMessage = "Aucune note sur ce matchup";

    private readonly ScenarioContextApi _context;
    private readonly NotesState _state;
    private readonly MatchupSteps _matchupSteps;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    /// <param name="state">Les notes du scénario, injectées par Reqnroll.</param>
    /// <param name="matchupSteps">Les étapes du matchup, pour lancer une partie.</param>
    public LiveNoteSteps(ScenarioContextApi context, NotesState state, MatchupSteps matchupSteps)
    {
        _context = context;
        _state = state;
        _matchupSteps = matchupSteps;
    }

    /// <summary>Une partie est en cours contre un adversaire connu.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    [Given("{string} joue une partie {string} avec {string} contre {string} en {string}")]
    public async Task GivenLiveMatchupAsync(string riotId, string mode, string champion, string opponent, string role)
    {
        await _matchupSteps.WhenGameStartsInRoleAsync(riotId, mode, champion, role);
        await _matchupSteps.WhenEnemyPlaysAsync(opponent, role);
    }

    /// <summary>Vérifie qu'une note est affichée pendant la partie.</summary>
    /// <param name="text">Le texte.</param>
    [Then("l'écran \"Partie en cours\" affiche la note {string}")]
    public void ThenLiveScreenShowsNote(string text)
    {
        ShowLiveNotes();
        _state.Focused = Assert.Single(_state.Displayed, n => n.Text == text);
    }

    /// <summary>Vérifie les notes affichées pendant la partie, dans l'ordre.</summary>
    /// <param name="table">Colonne note.</param>
    [Then("l'écran \"Partie en cours\" affiche les notes dans cet ordre :")]
    public void ThenLiveScreenShowsNotesInOrder(Table table)
    {
        ShowLiveNotes();
        Assert.Equal(table.Rows.Select(r => r["note"]), _state.Displayed.Select(n => n.Text));
    }

    /// <summary>Vérifie que d'autres notes restent accessibles.</summary>
    [Then("le bouton \"Voir toutes les notes\" est proposé")]
    public void ThenAllNotesButtonIsOffered() => Assert.True(_context.LastLive.NotesCount > _context.LastLive.RecentNotes.Count);

    /// <summary>Vérifie que toutes les notes du matchup sont à l'écran.</summary>
    /// <param name="count">Nombre attendu.</param>
    [Then("les {int} notes du matchup sont affichées")]
    public void ThenAllNotesAreDisplayed(int count) => Assert.Equal(count, _state.Displayed.Count);

    /// <summary>Vérifie que l'écran reçoit la note sans l'identifiant qui permettrait d'y toucher.</summary>
    /// <param name="text">Le texte.</param>
    [Then("la note {string} ne peut être ni modifiée ni supprimée")]
    public void ThenNoteIsReadOnly(string text)
    {
        using JsonDocument live = JsonDocument.Parse(_context.LastLiveJson);
        JsonElement note = Assert.Single(live.RootElement.GetProperty("recentNotes").EnumerateArray().ToList(), n => n.GetProperty("text").GetString() == text);

        Assert.False(note.TryGetProperty("id", out _));
    }

    /// <summary>Vérifie qu'aucune saisie n'est proposée pendant la partie.</summary>
    [Then("aucune nouvelle note ne peut être écrite")]
    public void ThenNoNoteCanBeWritten() => Assert.Null(_context.LastLive.NotePrompt);

    /// <summary>Vérifie qu'aucune note n'est à l'écran.</summary>
    [Then("aucune note n'est affichée")]
    public void ThenNoNoteIsDisplayed() => Assert.Empty(_context.LastLive.RecentNotes);

    private void ShowLiveNotes()
    {
        _state.Displayed = _context.LastLive.RecentNotes.Select(n => new MatchupNoteDto { Heading = n.Heading, Win = n.Win, Text = n.Text }).ToList();
    }
}
