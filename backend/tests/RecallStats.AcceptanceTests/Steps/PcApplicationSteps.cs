using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de l'application PC (US-4.1) : qui lit le jeu, et qui ne fait que regarder la situation.</summary>
[Binding]
public class PcApplicationSteps
{
    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public PcApplicationSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Ouvre l'application sur le PC où l'on joue.</summary>
    [Given("l'application PC est ouverte")]
    public void GivenPcApplicationIsOpen() => _context.Live.IsOpen = true;

    /// <summary>Regarde RecallStats sans application PC : rien ne lit le jeu.</summary>
    [Given("RecallStats est ouvert dans un navigateur, sans l'application PC")]
    public void GivenOnlyBrowserIsOpen() => _context.Live.IsOpen = false;

    /// <summary>L'application PC a déjà envoyé la partie.</summary>
    /// <param name="mode">Le mode.</param>
    /// <param name="riotId">Le joueur du PC.</param>
    /// <param name="champion">Le champion joué.</param>
    [Given("l'application PC a reconnu la partie {string} de {string} avec {string}")]
    public async Task GivenPcApplicationSawGameAsync(string mode, string riotId, string champion)
    {
        _context.Live.Game = LiveGames.Start(riotId, mode, champion);
        await _context.LoadLiveAsync();
    }

    /// <summary>Regarde la situation depuis un navigateur, qui ne lit pas le jeu.</summary>
    [When("j'ouvre RecallStats dans un navigateur")]
    public async Task WhenIOpenBrowserAsync()
    {
        _context.Live.IsOpen = false;
        await _context.LoadLiveAsync();
    }

    /// <summary>Ferme l'application PC, assez longtemps pour que la partie soit crue terminée, puis la rouvre ; la partie continue.</summary>
    /// <param name="minutes">Durée de la fermeture.</param>
    /// <exception cref="InvalidOperationException">Aucune partie n'est en cours.</exception>
    [When("je ferme l'application PC pendant {int} minutes puis la rouvre")]
    public async Task WhenIReopenPcApplicationAsync(int minutes)
    {
        LiveClientGameDto game = _context.Live.Game ?? throw new InvalidOperationException("Aucune partie en cours.");
        _context.Live.IsOpen = false;
        _context.Time.Advance(TimeSpan.FromMinutes(minutes));
        game.GameTimeSeconds += minutes * 60;
        await _context.LoadLiveAsync();
        Assert.Equal(LiveGameStatus.Waiting, _context.LastLive.Status);

        _context.Live.IsOpen = true;
        await _context.LoadLiveAsync();
    }
}
