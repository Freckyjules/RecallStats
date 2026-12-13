using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la fonctionnalité « Compte suivi », jouées sur l'API.</summary>
/// <remarks>« Afficher » un message signifie ici que l'API renvoie ce message : l'écran le reprend tel quel.</remarks>
[Binding]
public class TrackedAccountSteps
{
    private const string TrackedAccountUrl = "/api/tracked-account";

    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public TrackedAccountSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Déclare chez le faux Riot un joueur ayant joué sur un serveur.</summary>
    /// <param name="riotId">Riot ID officiel.</param>
    /// <param name="region">Code du serveur.</param>
    [Given("le joueur {string} existe sur le serveur {string}")]
    public void GivenPlayerExists(string riotId, string region) => _context.Riot.AddPlayer(riotId, region);

    /// <summary>S'assure que le faux Riot ne connaît pas ce joueur sur ce serveur.</summary>
    /// <param name="riotId">Riot ID saisi.</param>
    /// <param name="region">Code du serveur.</param>
    [Given("aucun joueur {string} n'existe sur le serveur {string}")]
    [Given("{string} n'a jamais joué sur le serveur {string}")]
    public void GivenPlayerDoesNotExist(string riotId, string region) => _context.Riot.RemovePlayer(riotId, region);

    /// <summary>Part d'une base vierge ; c'est l'état de départ de chaque scénario.</summary>
    [Given("aucun compte n'est suivi")]
    public void GivenNoAccountIsTracked()
    {
    }

    /// <summary>Déclare un compte suivi par l'API, comme le ferait le joueur.</summary>
    /// <param name="riotId">Riot ID officiel.</param>
    /// <param name="region">Code du serveur.</param>
    [Given("le compte suivi est {string} sur le serveur {string}")]
    public async Task GivenAccountIsTrackedAsync(string riotId, string region)
    {
        _context.Riot.AddPlayer(riotId, region);
        HttpResponseMessage response = await PutAsync(riotId, region);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>Met le faux Riot en panne.</summary>
    [Given("le service Riot est indisponible")]
    public void GivenRiotIsUnavailable() => _context.Riot.IsUnavailable = true;

    /// <summary>Envoie la déclaration du compte suivi.</summary>
    /// <param name="riotId">Riot ID saisi.</param>
    /// <param name="region">Code du serveur choisi.</param>
    [When("je déclare le Riot ID {string} sur le serveur {string}")]
    public async Task WhenIDeclareAsync(string riotId, string region) => _context.LastResponse = await PutAsync(riotId, region);

    /// <summary>Demande ce que l'écran d'accueil affiche : le compte suivi.</summary>
    [When("j'ouvre l'application")]
    public async Task WhenIOpenTheApplicationAsync()
    {
        _context.LastResponse = await _context.Client.GetAsync(TrackedAccountUrl);
        if (_context.LastResponse.IsSuccessStatusCode)
        {
            await _context.LoadLiveAsync();
        }
    }

    /// <summary>Ferme et rouvre l'application, puis demande le compte suivi.</summary>
    [When("je relance l'application")]
    public async Task WhenIRestartTheApplicationAsync()
    {
        _context.Restart();
        _context.LastResponse = await _context.Client.GetAsync(TrackedAccountUrl);
    }

    /// <summary>Vérifie le compte suivi enregistré.</summary>
    /// <param name="riotId">Riot ID attendu, avec sa casse officielle.</param>
    /// <param name="region">Code du serveur attendu.</param>
    [Then("le compte suivi est {string} sur le serveur {string}")]
    [Then("le compte suivi est toujours {string} sur le serveur {string}")]
    public async Task ThenTrackedAccountIsAsync(string riotId, string region)
    {
        TrackedAccountDto? account = await _context.Client.GetFromJsonAsync<TrackedAccountDto>(TrackedAccountUrl, ScenarioContextApi.JsonOptions);

        Assert.NotNull(account);
        Assert.Equal(riotId, account.RiotId);
        Assert.Equal(region, account.Region);
    }

    /// <summary>Vérifie le serveur présélectionné du formulaire de déclaration.</summary>
    /// <param name="region">Code du serveur attendu.</param>
    [Then("le serveur {string} est présélectionné")]
    public async Task ThenRegionIsPreselectedAsync(string region)
    {
        Assert.Equal(HttpStatusCode.NotFound, _context.LastResponse.StatusCode);
        List<RegionDto>? regions = await _context.Client.GetFromJsonAsync<List<RegionDto>>($"{TrackedAccountUrl}/regions", ScenarioContextApi.JsonOptions);

        Assert.NotNull(regions);
        Assert.Equal(region, Assert.Single(regions, r => r.IsDefault).Code);
    }

    /// <summary>Le formulaire n'est affiché que si aucun compte n'est suivi.</summary>
    [Then("aucun Riot ID ne m'est demandé")]
    public void ThenNoRiotIdIsAsked() => Assert.Equal(HttpStatusCode.OK, _context.LastResponse.StatusCode);

    /// <summary>Vérifie le message renvoyé pour l'utilisateur.</summary>
    /// <param name="message">Message attendu.</param>
    [Then("le message {string} est affiché")]
    public async Task ThenMessageIsDisplayedAsync(string message)
    {
        List<string?> displayed = new List<string?>();
        if (_context.HasLastResponse && !_context.LastResponse.IsSuccessStatusCode)
        {
            displayed.Add((await _context.ReadLastAsync<ProblemDetails>()).Detail);
        }

        if (_context.TopItems is { IsPaused: true })
        {
            displayed.Add(TopPlayerItemsSteps.PausedMessage);
        }

        if (_context.LastHistory is { Points.Count: < 2 })
        {
            displayed.Add(RankHistorySteps.NotEnoughPointsMessage);
        }

        if (_context.HasLive)
        {
            displayed.Add(LiveGameSteps.MessageOf(_context.LastLive.Status));
            if (_context.LastLive is { Matchup: not null, NotesCount: 0 })
            {
                displayed.Add(LiveNoteSteps.NoNoteMessage);
            }
        }

        Assert.Contains(message, displayed);
    }

    private async Task<HttpResponseMessage> PutAsync(string riotId, string region)
    {
        TrackAccountRequestDto request = new TrackAccountRequestDto { RiotId = riotId, Region = region };
        return await _context.Client.PutAsJsonAsync(TrackedAccountUrl, request);
    }
}
