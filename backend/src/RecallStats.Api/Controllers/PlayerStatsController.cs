using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée des statistiques du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/player-stats")]
[Produces("application/json")]
public class PlayerStatsController : ControllerBase
{
    private readonly IPlayerStatsService _playerStatsService;

    /// <summary>Initialise le contrôleur avec le service des statistiques.</summary>
    /// <param name="playerStatsService">Le service applicatif des statistiques.</param>
    public PlayerStatsController(IPlayerStatsService playerStatsService)
    {
        _playerStatsService = playerStatsService;
    }

    /// <summary>Met à jour puis renvoie le rang, les LP, les victoires et les défaites du compte suivi.</summary>
    /// <param name="query">La période : <c>Season</c> (défaut), <c>Last30Days</c>, ou <c>Custom</c> avec <c>from</c> et <c>to</c> (AAAA-MM-JJ).</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les statistiques (les dernières connues si Riot ne répond pas), <c>400</c> si la période est invalide, <c>404</c> si aucun compte n'est suivi, <c>503</c> si Riot ne répond pas et qu'aucune statistique n'a jamais été chargée.</returns>
    [HttpGet]
    [EndpointSummary("Statistiques du compte suivi")]
    [EndpointDescription("Lit le classement du moment chez Riot et compte les victoires et défaites de la période. Les parties déjà lues sont gardées en local ; si Riot ne répond pas, renvoie les dernières statistiques connues avec refreshFailed.")]
    [ProducesResponseType<PlayerStatsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<PlayerStatsDto>> GetAsync([FromQuery] PlayerStatsQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<PlayerStatsDto> result = await _playerStatsService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
