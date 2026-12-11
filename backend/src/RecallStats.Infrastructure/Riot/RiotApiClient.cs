using Polly;
using RecallStats.Application.Common;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Base des clients de l'API Riot : traduit l'absence de réponse et les refus en panne du service.</summary>
public abstract class RiotApiClient
{
    /// <summary>Nom du service, affiché à l'utilisateur quand il ne répond pas.</summary>
    public const string ServiceName = "Riot";

    private readonly HttpClient _httpClient;

    /// <summary>Initialise le client ; le <see cref="HttpClient"/> porte déjà la clé, les délais et les nouvelles tentatives.</summary>
    /// <param name="httpClient">Le client HTTP configuré pour Riot.</param>
    protected RiotApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>Envoie une requête GET à Riot.</summary>
    /// <param name="uri">L'adresse complète.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La réponse, quel que soit son code.</returns>
    /// <exception cref="ExternalServiceUnavailableException">Riot est injoignable, ne répond pas à temps ou refuse encore après plusieurs tentatives.</exception>
    protected async Task<HttpResponseMessage> SendAsync(Uri uri, CancellationToken ct)
    {
        try
        {
            return await _httpClient.GetAsync(uri, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Riot est injoignable.", ex);
        }
        catch (ExecutionRejectedException ex)
        {
            // Délai total dépassé ou circuit ouvert après trop d'échecs : la stratégie de résilience abandonne.
            throw new ExternalServiceUnavailableException(ServiceName, "Riot ne répond plus après plusieurs tentatives.", ex);
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Riot n'a pas répondu à temps.", ex);
        }
    }

    /// <summary>Lève une panne si Riot a refusé la requête.</summary>
    /// <param name="response">La réponse de Riot.</param>
    /// <exception cref="ExternalServiceUnavailableException">Le code de réponse n'est pas un succès.</exception>
    protected static void EnsureAvailable(HttpResponseMessage response)
    {
        // 401/403 : clé absente ou expirée (clé de développement valable 24 h) ; 429 : quota dépassé ; 5xx : panne Riot.
        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalServiceUnavailableException(ServiceName,
                $"Riot a répondu {(int)response.StatusCode} sur {response.RequestMessage?.RequestUri?.AbsolutePath}.");
        }
    }
}
