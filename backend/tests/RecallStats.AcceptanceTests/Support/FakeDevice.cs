using System.Net.Http.Json;
using RecallStats.Api.RequestedPlayers;
using RecallStats.Application.Dtos;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux appareil : retient le dernier compte déclaré et l'annonce à chaque demande, comme le front.</summary>
public class FakeDevice
{
    private TrackedAccountDto? _account;

    /// <summary>Initialise un appareil neuf, sans compte.</summary>
    public FakeDevice()
    {
        _account = null;
    }

    /// <summary>Branche l'appareil sur un lancement de l'API ; il garde son compte d'un lancement à l'autre.</summary>
    /// <param name="application">L'API lancée.</param>
    /// <returns>Le client HTTP de l'appareil.</returns>
    public HttpClient Connect(RecallStatsApplication application) => application.CreateDefaultClient(new AccountHandler(this));

    private sealed class AccountHandler : DelegatingHandler
    {
        private readonly FakeDevice _device;

        public AccountHandler(FakeDevice device)
        {
            _device = device;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (_device._account is not null)
            {
                request.Headers.Add(HeaderRequestedPlayer.RiotIdHeader, Uri.EscapeDataString(_device._account.RiotId));
                request.Headers.Add(HeaderRequestedPlayer.RegionHeader, _device._account.Region);
            }

            HttpResponseMessage response = await base.SendAsync(request, ct);
            if (request.Method == HttpMethod.Put && request.RequestUri?.AbsolutePath == "/api/tracked-account" && response.IsSuccessStatusCode)
            {
                // Le corps est mis en mémoire : l'étape pourra encore le lire.
                await response.Content.LoadIntoBufferAsync(ct);
                _device._account = await response.Content.ReadFromJsonAsync<TrackedAccountDto>(ScenarioContextApi.JsonOptions, ct);
            }

            return response;
        }
    }
}
