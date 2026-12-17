using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la détection de la partie en cours (US-2.1), jouées sur l'API avec une fausse application PC.</summary>
/// <remarks>L'écran affiché découle de la situation renvoyée par l'API : c'est la même règle que dans l'application.</remarks>
[Binding]
public class LiveGameSteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public LiveGameSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Message affiché pour une situation.</summary>
    /// <param name="status">La situation.</param>
    /// <returns>Le message, ou <c>null</c> quand l'écran montre le matchup.</returns>
    public static string? MessageOf(LiveGameStatus status)
    {
        return status switch
        {
            LiveGameStatus.Waiting => "En attente d'une partie",
            LiveGameStatus.UnsupportedMode => "Mode non pris en charge",
            LiveGameStatus.OtherAccount => "Cette partie est jouée avec un autre compte que le compte suivi",
            _ => null
        };
    }

    /// <summary>Lance une partie, que l'application remarque.</summary>
    /// <param name="riotId">Le joueur de la machine.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="champion">Le champion joué.</param>
    [Given("{string} joue une partie {string} avec {string}")]
    [When("{string} lance une partie {string} avec {string}")]
    public async Task WhenGameStartsAsync(string riotId, string mode, string champion)
    {
        _context.Riot.AddPlayer(riotId, "EUW");
        _context.Live.Game = LiveGames.Start(riotId, mode, champion);
        LiveGames.AddEnemies(_context.Live.Game);
        await _context.LoadLiveAsync();
    }

    /// <summary>Une partie a commencé avant l'ouverture de l'application.</summary>
    /// <param name="riotId">Le joueur de la machine.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="minutes">Depuis combien de minutes.</param>
    [Given("{string} est en partie {string} avec {string} depuis {int} minutes")]
    public void GivenGameAlreadyStarted(string riotId, string mode, string champion, int minutes)
    {
        _context.Live.Game = LiveGames.Start(riotId, mode, champion);
        _context.Live.Game.GameTimeSeconds = minutes * 60;
    }

    /// <summary>Pendant la sélection des champions, l'API locale du jeu n'existe pas encore.</summary>
    /// <param name="riotId">Le joueur de la machine.</param>
    /// <param name="champion">Le champion choisi.</param>
    [When("{string} est en sélection des champions avec {string}")]
    public async Task WhenInChampionSelectAsync(string riotId, string champion)
    {
        _context.Live.Game = null;
        await _context.LoadLiveAsync();
    }

    /// <summary>Lance ce qui n'est pas une vraie partie.</summary>
    /// <param name="riotId">Le joueur de la machine.</param>
    /// <param name="activity">L'activité.</param>
    [When(@"^""(.*)"" lance (une partie en spectateur|un replay|l'outil d'entraînement)$")]
    public async Task WhenOtherActivityStartsAsync(string riotId, string activity)
    {
        _context.Live.Game = LiveGames.Start(riotId, "Solo/Duo", "Ahri");
        if (activity == "l'outil d'entraînement")
        {
            _context.Live.Game.GameMode = "PRACTICETOOL";
        }
        else
        {
            // Spectateur et replay : le jeu annonce une partie, mais aucun joueur actif.
            _context.Live.Game.ActiveRiotId = null;
        }

        await _context.LoadLiveAsync();
    }

    /// <summary>Aucune partie ouverte.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    [Given("{string} n'est pas en partie")]
    public void GivenNotInGame(string riotId) => _context.Live.Game = null;

    /// <summary>Jeu fermé.</summary>
    [Given("League of Legends n'est pas lancé")]
    public void GivenGameIsClosed() => _context.Live.Game = null;

    /// <summary>Ouvre l'écran de la partie en cours.</summary>
    [When("j'ouvre l'écran \"Partie en cours\"")]
    public async Task WhenIOpenLiveScreenAsync() => await _context.LoadLiveAsync();

    /// <summary>Suit le compte qui joue, sur le serveur du compte suivi jusque-là.</summary>
    [When("j'appuie sur \"Suivre ce compte\"")]
    public async Task WhenIFollowPlayingAccountAsync()
    {
        TrackAccountRequestDto request = new TrackAccountRequestDto { RiotId = _context.LastLive.OtherRiotId ?? string.Empty, Region = "EUW" };
        HttpResponseMessage response = await _context.Client.PutAsJsonAsync("/api/tracked-account", request);
        response.EnsureSuccessStatusCode();
        await _context.LoadLiveAsync();
    }

    /// <summary>La partie se termine par une victoire : le jeu se ferme et Riot publie le résultat.</summary>
    [When("la partie se termine")]
    public async Task WhenGameEndsAsync()
    {
        LiveClientGameDto game = _context.Live.Game ?? throw new InvalidOperationException("Aucune partie à terminer.");
        _context.Live.Game = null;
        _context.Time.Advance(TimeSpan.FromMinutes(1));
        if (LiveGameModes.IsSupported(game.GameMode))
        {
            // Riot publie la partie avec l'adversaire réellement rencontré dans la lane, quand le jeu le donnait.
            LiveClientPlayerDto player = game.Players[0];
            LiveClientPlayerDto? opponent = game.Players.FirstOrDefault(p => p.Team != player.Team && p.Role is not null && p.Role == player.Role);
            DateTimeOffset end = _context.Time.GetUtcNow().AddSeconds(-50);
            if (player.Role is LaneRole role && opponent is not null)
            {
                _context.Riot.PlayGame(RankedQueue.SoloDuo, end, true, player.ChampionId, opponent.ChampionId, role);
            }
            else
            {
                _context.Riot.PlayGame(RankedQueue.SoloDuo, end, true, player.ChampionId);
            }
        }

        await _context.LoadLiveAsync();
        await _context.LoadStatsAsync();
    }

    /// <summary>Vérifie que l'écran de la partie en cours est affiché.</summary>
    [Then("l'écran \"Partie en cours\" est affiché")]
    public void ThenLiveScreenIsDisplayed() => Assert.Equal(LiveGameStatus.InGame, _context.LastLive.Status);

    /// <summary>Vérifie que rien n'a fait basculer vers l'écran de la partie en cours.</summary>
    [Then("l'écran \"Partie en cours\" n'est pas affiché")]
    [Then("l'écran des statistiques est affiché")]
    public void ThenLiveScreenIsNotDisplayed() => Assert.Equal(LiveGameStatus.Waiting, _context.LastLive.Status);

    /// <summary>Vérifie le champion affiché.</summary>
    /// <param name="champion">Le nom attendu.</param>
    [Then("le champion affiché est {string}")]
    public void ThenChampionIs(string champion) => Assert.Equal(champion, _context.LastLive.Champion?.Name);

    /// <summary>Vérifie que l'application propose de suivre le compte qui joue.</summary>
    [Then("le bouton \"Suivre ce compte\" est proposé")]
    public void ThenFollowButtonIsOffered() => Assert.False(string.IsNullOrEmpty(_context.LastLive.OtherRiotId));

    /// <summary>Vérifie que la partie terminée est comptée.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    [Then("les statistiques de {string} sont mises à jour")]
    public async Task ThenStatsAreUpdatedAsync(string riotId) => Assert.Equal(1, (await _context.CurrentStatsAsync()).Queues[0].Wins);

    /// <summary>Vérifie qu'une note est proposée.</summary>
    [Then("l'application propose d'écrire une note sur le matchup")]
    public void ThenNoteIsProposed() => Assert.NotNull(_context.LastLive.NotePrompt);
}
