using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Point d'entrée de la lecture progressive des parties de la saison.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/match-sync")]
[Produces("application/json")]
public class MatchSyncController : ControllerBase
{
    private readonly IMatchSyncService _matchSyncService;

    /// <summary>Initialise le contrôleur avec le service de synchronisation.</summary>
    /// <param name="matchSyncService">Le service applicatif de synchronisation.</param>
    public MatchSyncController(IMatchSyncService matchSyncService)
    {
        _matchSyncService = matchSyncService;
    }

    /// <summary>Lit un paquet de parties encore inconnues et renvoie l'avancement.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec l'avancement, <c>404</c> si aucun compte n'est suivi, <c>503</c> si Riot ne répond pas.</returns>
    [HttpPost]
    [EndpointSummary("Synchroniser les parties")]
    [EndpointDescription("À rappeler toutes les 20 secondes tant que pending n'est pas à 0, pour rester sous la limite d'appels de Riot.")]
    [ProducesResponseType<MatchSyncDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<MatchSyncDto>> SyncNextAsync(CancellationToken ct)
    {
        Result<MatchSyncDto> result = await _matchSyncService.SyncNextAsync(ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
