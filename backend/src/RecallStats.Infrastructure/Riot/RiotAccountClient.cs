using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Recherche de comptes via les API Account-v1 et Summoner-v4 de Riot.</summary>
public class RiotAccountClient : IRiotAccountClient
{
    /// <summary>Nom du service, affiché à l'utilisateur quand il ne répond pas.</summary>
    public const string ServiceName = "Riot";

    private readonly HttpClient _httpClient;
    private readonly ILogger<RiotAccountClient> _logger;

    /// <summary>Initialise le client ; le <see cref="HttpClient"/> porte déjà la clé et le délai d'attente.</summary>
    /// <param name="httpClient">Le client HTTP configuré pour Riot.</param>
    /// <param name="logger">Le journal des appels.</param>
    public RiotAccountClient(HttpClient httpClient, ILogger<RiotAccountClient> logger)
    {
        _httpClient = httpClient;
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

    private async Task<HttpResponseMessage> SendAsync(Uri uri, CancellationToken ct)
    {
        try
        {
            return await _httpClient.GetAsync(uri, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Riot est injoignable.", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Riot n'a pas répondu à temps.", ex);
        }
    }

    private static void EnsureAvailable(HttpResponseMessage response)
    {
        // 401/403 : clé absente ou expirée (clé de développement valable 24 h) ; 429 : quota dépassé ; 5xx : panne Riot.
        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalServiceUnavailableException(ServiceName,
                $"Riot a répondu {(int)response.StatusCode} sur {response.RequestMessage?.RequestUri?.AbsolutePath}.");
        }
    }
}
