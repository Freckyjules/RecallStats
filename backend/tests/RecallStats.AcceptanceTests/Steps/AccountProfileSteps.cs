using System.Net.Http.Json;
using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la carte du compte suivi (US-1.9), jouées sur l'API.</summary>
[Binding]
public class AccountProfileSteps
{
    private readonly ScenarioContextApi _context;
    private AccountProfileDto _profile;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public AccountProfileSteps(ScenarioContextApi context)
    {
        _context = context;
        _profile = new AccountProfileDto();
    }

    /// <summary>Donne au joueur une icône de profil et un niveau chez le faux Riot.</summary>
    /// <param name="riotId">Le Riot ID.</param>
    /// <param name="profileIconId">Numéro de l'icône.</param>
    /// <param name="summonerLevel">Niveau du compte.</param>
    [Given("{string} a l'icône de profil {int} et le niveau {int} chez Riot")]
    public void GivenSummoner(string riotId, int profileIconId, int summonerLevel) => _context.Riot.SetSummoner(riotId, profileIconId, summonerLevel);

    /// <summary>Lit le profil affiché sur la carte du compte suivi.</summary>
    [When("j'ouvre la carte du compte suivi")]
    public async Task WhenIOpenAccountCardAsync()
    {
        _profile = await _context.Client.GetFromJsonAsync<AccountProfileDto>("/api/tracked-account/profile", ScenarioContextApi.JsonOptions)
            ?? new AccountProfileDto();
    }

    /// <summary>Vérifie l'icône et le niveau.</summary>
    /// <param name="profileIconId">Numéro de l'icône attendue.</param>
    /// <param name="summonerLevel">Niveau attendu.</param>
    [Then("la carte du compte affiche l'icône de profil {int} et le niveau {int}")]
    public void ThenCardShowsIcon(int profileIconId, int summonerLevel)
    {
        Assert.Equal(FakeProfileIconCatalog.UrlOf(profileIconId), _profile.ProfileIconUrl);
        Assert.Equal(summonerLevel, _profile.SummonerLevel);
    }

    /// <summary>Vérifie que la carte est servie, sans icône ni niveau.</summary>
    [Then("la carte du compte s'affiche sans icône de profil ni niveau")]
    public void ThenCardHasNoIcon()
    {
        Assert.Equal(string.Empty, _profile.ProfileIconUrl);
        Assert.Null(_profile.SummonerLevel);
    }

    /// <summary>Vérifie le champion du bandeau.</summary>
    /// <param name="champion">Le champion attendu.</param>
    [Then("le bandeau de la carte montre {string}")]
    public void ThenBannerShows(string champion) => Assert.Equal(champion, _profile.BannerChampion?.Name);

    /// <summary>Vérifie que le bandeau n'a pas d'image.</summary>
    [Then("le bandeau de la carte est uni")]
    public void ThenBannerIsPlain() => Assert.Null(_profile.BannerChampion);

    /// <summary>Vérifie l'historique gardé par l'application.</summary>
    /// <param name="date">Date de début du suivi, au format <c>jj/mm/aaaa</c>.</param>
    /// <param name="games">Nombre de parties attendu.</param>
    /// <param name="notes">Nombre de notes attendu.</param>
    [Then("la carte du compte indique un suivi depuis le {word}, {int} parties enregistrées et {int} notes")]
    public void ThenCardShowsHistory(string date, int games, int notes)
    {
        Assert.Equal(RankParser.Date(date), DateOnly.FromDateTime(_profile.TrackedSince.UtcDateTime));
        Assert.Equal(games, _profile.GamesCount);
        Assert.Equal(notes, _profile.NotesCount);
    }
}
