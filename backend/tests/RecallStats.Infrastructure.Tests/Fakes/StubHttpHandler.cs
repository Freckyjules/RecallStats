using System.Net;
using System.Text;

namespace RecallStats.Infrastructure.Tests.Fakes;

/// <summary>Faux réseau : renvoie une réponse JSON choisie d'après l'adresse demandée.</summary>
public class StubHttpHandler : HttpMessageHandler
{
    private readonly Func<Uri, string?> _respond;

    /// <summary>Initialise le faux réseau.</summary>
    /// <param name="respond">Donne le JSON d'une adresse, ou <c>null</c> pour répondre 404.</param>
    public StubHttpHandler(Func<Uri, string?> respond)
    {
        _respond = respond;
    }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? json = request.RequestUri is null ? null : _respond(request.RequestUri);
        HttpResponseMessage response = new HttpResponseMessage(json is null ? HttpStatusCode.NotFound : HttpStatusCode.OK)
        {
            Content = new StringContent(json ?? "{}", Encoding.UTF8, "application/json"),
            RequestMessage = request
        };
        return Task.FromResult(response);
    }
}
