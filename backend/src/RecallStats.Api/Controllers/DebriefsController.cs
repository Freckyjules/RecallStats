using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée du débrief de partie du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/debriefs")]
[Produces("application/json")]
public class DebriefsController : ControllerBase
{
    private readonly IDebriefService _debriefService;

    /// <summary>Initialise le contrôleur avec le service des débriefs.</summary>
    /// <param name="debriefService">Le service applicatif des débriefs.</param>
    public DebriefsController(IDebriefService debriefService)
    {
        _debriefService = debriefService;
    }

    /// <summary>Prépare le débrief d'une partie.</summary>
    /// <param name="matchId">La partie, telle que l'annonce la fin de partie.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le débrief, <c>400</c> si la partie n'a pas d'adversaire de lane, <c>404</c> si la partie ou le compte est inconnu.</returns>
    [HttpGet("{matchId}")]
    [EndpointSummary("Débrief d'une partie")]
    [EndpointDescription("Résumé de la partie et débriefs déjà enregistrés sur le même matchup, du plus récent au plus ancien.")]
    [ProducesResponseType<DebriefDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DebriefDto>> GetAsync(string matchId, CancellationToken ct)
    {
        Result<DebriefDto> result = await _debriefService.GetAsync(matchId, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Enregistre le débrief d'une partie.</summary>
    /// <param name="request">La partie, les notes et le point clé.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>204</c>, <c>400</c> si le débrief est vide ou une note hors échelle, <c>404</c> si la partie est inconnue, <c>409</c> s'il est déjà enregistré.</returns>
    [HttpPost]
    [EndpointSummary("Enregistrer le débrief d'une partie")]
    [EndpointDescription("Un débrief par partie ; le point clé devient une note du matchup et clôt la fin de partie annoncée.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> SaveAsync([FromBody] SaveDebriefRequestDto request, CancellationToken ct)
    {
        Result result = await _debriefService.SaveAsync(request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return NoContent();
    }
}
