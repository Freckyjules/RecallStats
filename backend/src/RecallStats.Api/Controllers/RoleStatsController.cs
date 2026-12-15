using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée des statistiques par rôle du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/role-stats")]
[Produces("application/json")]
public class RoleStatsController : ControllerBase
{
    private readonly IRoleStatsService _roleStatsService;

    /// <summary>Initialise le contrôleur avec le service des stats par rôle.</summary>
    /// <param name="roleStatsService">Le service applicatif des stats par rôle.</param>
    public RoleStatsController(IRoleStatsService roleStatsService)
    {
        _roleStatsService = roleStatsService;
    }

    /// <summary>Renvoie le nombre de parties et le pourcentage de victoires de chaque rôle.</summary>
    /// <param name="query">Le type de partie (<c>SoloDuo</c>, <c>Flex</c>, <c>Normal</c>, tous s'il est absent) et la période, comme pour les statistiques.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les cinq rôles, <c>400</c> si la période est invalide, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Statistiques par rôle")]
    [EndpointDescription("Compte les parties gardées en local, remakes exclus ; n'interroge pas Riot. Les parties sont lues par /api/match-sync.")]
    [ProducesResponseType<RoleStatsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleStatsDto>> GetAsync([FromQuery] RoleStatsQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<RoleStatsDto> result = await _roleStatsService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
