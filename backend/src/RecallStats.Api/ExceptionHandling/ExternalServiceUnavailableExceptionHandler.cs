using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RecallStats.Application.Common;

namespace RecallStats.Api.ExceptionHandling;

/// <summary>Traduit l'indisponibilité d'un service externe en réponse <c>503</c> lisible par l'utilisateur.</summary>
public class ExternalServiceUnavailableExceptionHandler : IExceptionHandler
{
    /// <summary>Code stable renvoyé au front quand l'API Riot ne répond pas.</summary>
    public const string ErrorCode = "ExternalService.Unavailable";

    private readonly ILogger<ExternalServiceUnavailableExceptionHandler> _logger;

    /// <summary>Initialise le gestionnaire avec sa journalisation.</summary>
    /// <param name="logger">Le journal des pannes.</param>
    public ExternalServiceUnavailableExceptionHandler(ILogger<ExternalServiceUnavailableExceptionHandler> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ExternalServiceUnavailableException unavailable)
        {
            return false;
        }

        _logger.LogWarning(exception, "Service externe {ServiceName} indisponible", unavailable.ServiceName);

        ProblemDetails problem = new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = ErrorCode,
            Detail = $"Service {unavailable.ServiceName} indisponible, réessayez dans quelques instants"
        };
        problem.Extensions["code"] = ErrorCode;

        httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await httpContext.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
