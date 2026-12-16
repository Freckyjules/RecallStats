using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée des statistiques par champion du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/champion-stats")]
[Produces("application/json")]
public class ChampionStatsController : ControllerBase
{
    private readonly IChampionStatsService _championStatsService;

    /// <summary>Initialise le contrôleur avec le service des stats par champion.</summary>
    /// <param name="championStatsService">Le service applicatif des stats par champion.</param>
    public ChampionStatsController(IChampionStatsService championStatsService)
    {
        _championStatsService = championStatsService;
    }

    /// <summary>Renvoie les champions joués, du plus joué au moins joué, avec leurs parties, victoires, défaites et pourcentage.</summary>
    /// <param name="query">Le type de partie (<c>SoloDuo</c>, <c>Flex</c>, <c>Normal</c>, tous s'il est absent) et la période, comme pour les statistiques.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les champions joués, <c>400</c> si la période est invalide, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Statistiques par champion")]
    [EndpointDescription("Compte les parties gardées en local, remakes exclus ; n'interroge pas Riot. Les parties sont lues par /api/match-sync.")]
    [ProducesResponseType<ChampionStatsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ChampionStatsDto>> GetAsync([FromQuery] ChampionStatsQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<ChampionStatsDto> result = await _championStatsService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
