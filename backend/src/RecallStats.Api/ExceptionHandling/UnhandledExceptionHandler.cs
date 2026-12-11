using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace RecallStats.Api.ExceptionHandling;

/// <summary>Filet de sécurité : journalise toute exception non prévue et renvoie un <c>500</c> sans en divulguer le détail.</summary>
public class UnhandledExceptionHandler : IExceptionHandler
{
    /// <summary>Code stable renvoyé au front pour une erreur inattendue.</summary>
    public const string ErrorCode = "Server.Unexpected";

    private readonly ILogger<UnhandledExceptionHandler> _logger;

    /// <summary>Initialise le gestionnaire avec sa journalisation.</summary>
    /// <param name="logger">Le journal des erreurs.</param>
    public UnhandledExceptionHandler(ILogger<UnhandledExceptionHandler> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Erreur inattendue sur {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        ProblemDetails problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = ErrorCode,
            Detail = "Une erreur inattendue est survenue."
        };
        problem.Extensions["code"] = ErrorCode;

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
