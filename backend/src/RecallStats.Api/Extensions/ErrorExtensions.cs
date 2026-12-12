using Microsoft.AspNetCore.Mvc;
using RecallStats.Application.Common;

namespace RecallStats.Api.Extensions;

/// <summary>Traduction des erreurs métier en réponses HTTP <see cref="ProblemDetails"/>.</summary>
public static class ErrorExtensions
{
    /// <summary>Construit la réponse d'erreur correspondant à une erreur métier ; seul endroit qui choisit le code HTTP.</summary>
    /// <param name="controller">Le contrôleur qui répond.</param>
    /// <param name="error">L'erreur métier à traduire.</param>
    /// <returns>Une réponse <see cref="ProblemDetails"/> qui porte le <c>code</c> stable de l'erreur.</returns>
    public static ActionResult ToProblem(this ControllerBase controller, Error error)
    {
        int statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        ProblemDetails problem = new ProblemDetails
        {
            Status = statusCode,
            Title = error.Code,
            Detail = error.Message
        };
        problem.Extensions["code"] = error.Code;

        return controller.StatusCode(statusCode, problem);
    }
}
