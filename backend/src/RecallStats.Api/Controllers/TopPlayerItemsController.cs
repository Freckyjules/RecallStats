using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Enums;

namespace RecallStats.Api.Controllers;

/// <summary>Point d'entrée des objets des meilleurs joueurs.</summary>
[ApiController]
[Route("api/top-player-items")]
[Produces("application/json")]
public class TopPlayerItemsController : ControllerBase
{
    private readonly ITopPlayerItemsService _topPlayerItemsService;

    /// <summary>Initialise le contrôleur avec le service des objets des meilleurs joueurs.</summary>
    /// <param name="topPlayerItemsService">Le service applicatif.</param>
    public TopPlayerItemsController(ITopPlayerItemsService topPlayerItemsService)
    {
        _topPlayerItemsService = topPlayerItemsService;
    }

    /// <summary>Demande la recherche des parties d'un matchup et donne les objets de celles déjà trouvées.</summary>
    /// <param name="query">Les deux champions et le rôle.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les objets et l'avancement, <c>400</c> si un champion n'existe pas.</returns>
    [HttpPost("search")]
    [EndpointSummary("Objets des spécialistes ou des joueurs Master et plus")]
    [EndpointDescription("Solo/Duo d'EUW et de KR, 3 derniers patchs. `source=Specialists` (par défaut) : spécialistes Diamant I et plus du champion ; `source=Master` : tous les joueurs Master et plus. La recherche avance en tâche de fond : rappeler pour suivre l'avancement.")]
    [ProducesResponseType<TopPlayerItemsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TopPlayerItemsDto>> SearchAsync([FromBody] MatchupQueryDto query, [FromQuery] TopPlayerSource source, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<TopPlayerItemsDto> result = await _topPlayerItemsService.SearchAsync(query, source, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
