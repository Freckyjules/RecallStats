using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Point d'entrée de la liste des parties.</summary>
[ApiController]
[Route("api/games")]
[Produces("application/json")]
public class GamesController : ControllerBase
{
    private readonly IGameListService _gameListService;

    /// <summary>Initialise le contrôleur avec le service de la liste des parties.</summary>
    /// <param name="gameListService">Le service applicatif.</param>
    public GamesController(IGameListService gameListService)
    {
        _gameListService = gameListService;
    }

    /// <summary>Renvoie les dernières parties du joueur affiché, avec leur détail et leurs LP.</summary>
    /// <param name="query">Le type de partie (tous par défaut) et le nombre de parties, 10 par défaut.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les parties, <c>400</c> si la demande est invalide, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Liste des parties")]
    [EndpointDescription("Toutes, ou celles d'un matchup avec `championId`, `opponentId` et `role` (toutes files confondues). Les parties enregistrées sans leur détail, ou sans les chiffres de l'adversaire, sont complétées chez Riot, 10 au plus par demande ; si Riot ne répond pas, elles sont renvoyées sans.")]
    [ProducesResponseType<GameListDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GameListDto>> GetAsync([FromQuery] GameListQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<GameListDto> result = await _gameListService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
