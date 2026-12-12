using System.Net;
using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes du compte propre à chaque appareil (US-1.6) : un ami utilise RecallStats sur le sien, en même temps que moi.</summary>
[Binding]
public class OtherDeviceSteps
{
    private const string TrackedAccountUrl = "/api/tracked-account";

    private readonly ScenarioContextApi _context;
    private readonly HttpClient _friend;
    private LiveGameDto? _friendLive;

    /// <summary>Initialise les étapes avec l'état du scénario et l'appareil de l'ami, encore sans compte.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public OtherDeviceSteps(ScenarioContextApi context)
    {
        _context = context;
        _friend = context.OpenOtherDevice();
        _friendLive = null;
    }

    /// <summary>L'ami affiche un compte sur son appareil.</summary>
    /// <param name="riotId">Le compte affiché.</param>
    [Given("mon ami affiche le compte {string} sur son appareil")]
    public async Task GivenFriendDisplaysAsync(string riotId)
    {
        _context.Riot.AddPlayer(riotId, "EUW");
        await WhenFriendDeclaresAsync(riotId, "EUW");
    }

    /// <summary>L'ami déclare un compte depuis son appareil.</summary>
    /// <param name="riotId">Le Riot ID saisi.</param>
    /// <param name="region">Le serveur choisi.</param>
    [When("mon ami déclare le Riot ID {string} sur le serveur {string} depuis son appareil")]
    public async Task WhenFriendDeclaresAsync(string riotId, string region)
    {
        HttpResponseMessage response = await _friend.PutAsJsonAsync(TrackedAccountUrl, new TrackAccountRequestDto { RiotId = riotId, Region = region });
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Ouvre RecallStats là où aucun compte n'a encore été choisi.</summary>
    [When("j'ouvre RecallStats sur un nouvel appareil")]
    public async Task WhenIOpenNewDeviceAsync() => _context.LastResponse = await _friend.GetAsync(TrackedAccountUrl);

    /// <summary>L'application PC de l'ami envoie la partie qu'elle lit dans son jeu.</summary>
    /// <param name="riotId">Le compte avec lequel il joue.</param>
    /// <param name="mode">Le mode.</param>
    /// <param name="champion">Le champion joué.</param>
    [When("mon ami joue avec {string} une partie {string} avec {string}")]
    public async Task WhenFriendPlaysAsync(string riotId, string mode, string champion)
    {
        LiveClientGameDto game = LiveGames.Start(riotId, mode, champion);
        HttpResponseMessage response = await _friend.PostAsJsonAsync("/api/live-game/observation", game, ScenarioContextApi.JsonOptions);
        response.EnsureSuccessStatusCode();
        _friendLive = await response.Content.ReadFromJsonAsync<LiveGameDto>(ScenarioContextApi.JsonOptions);
    }

    /// <summary>Vérifie le compte affiché chez l'ami.</summary>
    /// <param name="riotId">Le compte attendu.</param>
    [Then("le compte suivi sur l'appareil de mon ami est {string}")]
    public async Task ThenFriendAccountIsAsync(string riotId)
    {
        TrackedAccountDto? account = await _friend.GetFromJsonAsync<TrackedAccountDto>(TrackedAccountUrl, ScenarioContextApi.JsonOptions);

        Assert.Equal(riotId, account?.RiotId);
    }

    /// <summary>Le formulaire est affiché quand l'appareil n'a pas de compte.</summary>
    [Then("mon Riot ID m'est demandé")]
    public void ThenRiotIdIsAsked() => Assert.Equal(HttpStatusCode.NotFound, _context.LastResponse.StatusCode);

    /// <summary>Vérifie la partie affichée chez l'ami.</summary>
    /// <param name="champion">Le champion attendu.</param>
    [Then("la partie affichée chez mon ami est jouée avec {string}")]
    public void ThenFriendGameIs(string champion)
    {
        Assert.Equal(LiveGameStatus.InGame, _friendLive?.Status);
        Assert.Equal(champion, _friendLive?.Champion?.Name);
    }

    /// <summary>Regarde ma situation sans rien envoyer : seule la mémoire de l'API peut répondre.</summary>
    /// <param name="champion">Le champion attendu.</param>
    [Then("la partie affichée chez moi est toujours jouée avec {string}")]
    public async Task ThenMyGameIsStillAsync(string champion)
    {
        _context.Live.IsOpen = false;
        await _context.LoadLiveAsync();

        Assert.Equal(LiveGameStatus.InGame, _context.LastLive.Status);
        Assert.Equal(champion, _context.LastLive.Champion?.Name);
    }
}
