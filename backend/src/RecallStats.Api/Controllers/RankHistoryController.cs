using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée de l'évolution du rang du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/rank-history")]
[Produces("application/json")]
public class RankHistoryController : ControllerBase
{
    private readonly IRankHistoryService _rankHistoryService;
    private readonly IRankImportService _rankImportService;

    /// <summary>Initialise le contrôleur avec le service de l'évolution du rang.</summary>
    /// <param name="rankHistoryService">Le service applicatif de l'évolution du rang.</param>
    /// <param name="rankImportService">Le service applicatif de l'import d'un historique.</param>
    public RankHistoryController(IRankHistoryService rankHistoryService, IRankImportService rankImportService)
    {
        _rankHistoryService = rankHistoryService;
        _rankImportService = rankImportService;
    }

    /// <summary>Renvoie la courbe d'évolution du rang, construite à partir des relevés de l'application.</summary>
    /// <param name="query">La file (<c>SoloDuo</c> par défaut), l'affichage (<c>PerGame</c> par défaut) et la période, comme pour les statistiques.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les points et les repères de l'axe, <c>400</c> si la période est invalide, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Évolution du rang")]
    [EndpointDescription("Riot ne garde pas l'historique des LP : la courbe commence au premier relevé de l'application. N'interroge pas Riot ; les relevés sont pris par la mise à jour des statistiques.")]
    [ProducesResponseType<RankHistoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RankHistoryDto>> GetAsync([FromQuery] RankHistoryQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<RankHistoryDto> result = await _rankHistoryService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Ajoute à l'historique les rangs antérieurs au premier relevé de l'application.</summary>
    /// <param name="request">Les rangs lus par l'application PC.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le bilan, <c>400</c> si un rang est inconnu, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpPost("import")]
    [EndpointSummary("Import d'un historique de rang")]
    [ProducesResponseType<RankImportResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RankImportResultDto>> ImportAsync([FromBody] RankImportRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<RankImportResultDto> result = await _rankImportService.ImportAsync(request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
