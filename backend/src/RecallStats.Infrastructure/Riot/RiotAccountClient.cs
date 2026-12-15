using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Recherche de comptes via les API Account-v1 et Summoner-v4 de Riot.</summary>
public class RiotAccountClient : RiotApiClient, IRiotAccountClient
{
    private readonly ILogger<RiotAccountClient> _logger;

    /// <summary>Initialise le client ; le <see cref="HttpClient"/> porte déjà la clé et les délais.</summary>
    /// <param name="httpClient">Le client HTTP configuré pour Riot.</param>
    /// <param name="logger">Le journal des appels.</param>
    public RiotAccountClient(HttpClient httpClient, ILogger<RiotAccountClient> logger)
        : base(httpClient)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<RiotAccountDto?> FindLeagueAccountAsync(string gameName, string tagLine, string region, CancellationToken ct)
    {
        Uri accountUri = new Uri(RiotRouting.AccountHost(region),
            $"/riot/account/v1/accounts/by-riot-id/{Uri.EscapeDataString(gameName)}/{Uri.EscapeDataString(tagLine)}");
        using HttpResponseMessage accountResponse = await SendAsync(accountUri, ct);

        // 400 : Riot refuse un Riot ID aux caractères invalides, qui ne peut donc correspondre à aucun joueur.
        if (accountResponse.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
        {
            _logger.LogInformation("Aucun compte Riot pour {GameName}#{TagLine}", gameName, tagLine);
            return null;
        }

        EnsureAvailable(accountResponse);
        RiotAccountResponse? account = await accountResponse.Content.ReadFromJsonAsync<RiotAccountResponse>(ct);
        if (account is null || string.IsNullOrEmpty(account.Puuid))
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Réponse Account-v1 vide ou illisible.");
        }

        // Un compte Riot existe sur tous les serveurs ; seul Summoner-v4 dit s'il a déjà joué sur celui-ci.
        Uri summonerUri = new Uri(RiotRouting.PlatformHost(region),
            $"/lol/summoner/v4/summoners/by-puuid/{Uri.EscapeDataString(account.Puuid)}");
        using HttpResponseMessage summonerResponse = await SendAsync(summonerUri, ct);
        if (summonerResponse.StatusCode == HttpStatusCode.NotFound)
        {
            _logger.LogInformation("Le compte {GameName}#{TagLine} n'a jamais joué sur {Region}", gameName, tagLine, region);
            return null;
        }

        EnsureAvailable(summonerResponse);

        return new RiotAccountDto
        {
            Puuid = account.Puuid,
            GameName = account.GameName ?? gameName,
            TagLine = account.TagLine ?? tagLine
        };
    }

    /// <inheritdoc />
    public async Task<RiotSummonerDto?> GetSummonerAsync(string puuid, string region, CancellationToken ct)
    {
        Uri summonerUri = new Uri(RiotRouting.PlatformHost(region), $"/lol/summoner/v4/summoners/by-puuid/{Uri.EscapeDataString(puuid)}");
        using HttpResponseMessage response = await SendAsync(summonerUri, ct);

        // 400 : un PUUID chiffré par une autre clé Riot ; 404 : le joueur n'a jamais joué sur ce serveur.
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
        {
            _logger.LogInformation("Aucun profil d'invocateur pour {Puuid} sur {Region}", puuid, region);
            return null;
        }

        EnsureAvailable(response);
        RiotSummonerResponse? summoner = await response.Content.ReadFromJsonAsync<RiotSummonerResponse>(ct);
        if (summoner is null)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Réponse Summoner-v4 vide ou illisible.");
        }

        return new RiotSummonerDto
        {
            ProfileIconId = summoner.ProfileIconId,
            SummonerLevel = (int)Math.Min(summoner.SummonerLevel, int.MaxValue)
        };
    }
}
