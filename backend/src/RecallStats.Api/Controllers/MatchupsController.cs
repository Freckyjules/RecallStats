using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée de la consultation d'un matchup hors partie.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/matchups")]
[Produces("application/json")]
public class MatchupsController : ControllerBase
{
    private readonly IMatchupService _matchupService;
    private readonly IMatchupPreparationService _preparationService;

    /// <summary>Initialise le contrôleur avec les services des matchups.</summary>
    /// <param name="matchupService">Le service applicatif des matchups.</param>
    /// <param name="preparationService">Le service applicatif de la préparation.</param>
    public MatchupsController(IMatchupService matchupService, IMatchupPreparationService preparationService)
    {
        _matchupService = matchupService;
        _preparationService = preparationService;
    }

    /// <summary>Décrit un matchup dans un rôle, avec l'historique du compte suivi.</summary>
    /// <param name="query">Les deux champions et le rôle.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le matchup, <c>400</c> si un champion n'existe pas, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Matchup hors partie")]
    [EndpointDescription("Mêmes champions, même rôle, toutes files confondues ; calculé sur les parties gardées en local. Le miroir est autorisé.")]
    [ProducesResponseType<MatchupDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MatchupDto>> GetAsync([FromQuery] MatchupQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<MatchupDto> result = await _matchupService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Réunit les matchups les plus joués, les difficiles et les points forts.</summary>
    /// <param name="query">Le nombre de matchups les plus joués voulu.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec la vue d'ensemble, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet("overview")]
    [EndpointSummary("Vue d'ensemble des matchups")]
    [EndpointDescription("Toutes files confondues, remakes exclus. Un matchup est difficile ou réussi à partir de 5 parties.")]
    [ProducesResponseType<MatchupOverviewDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MatchupOverviewDto>> GetOverviewAsync([FromQuery] MatchupOverviewQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<MatchupOverviewDto> result = await _preparationService.GetOverviewAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Liste les champions du joueur déjà joués contre un adversaire.</summary>
    /// <param name="query">L'adversaire et le rôle.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les résultats, <c>400</c> si le champion n'existe pas, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet("against")]
    [EndpointSummary("Mes champions contre un adversaire")]
    [EndpointDescription("Les meilleurs pourcentages d'abord ; un champion joué moins de 3 fois passe après les autres.")]
    [ProducesResponseType<IReadOnlyList<MatchupSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<MatchupSummaryDto>>> GetAgainstAsync([FromQuery] OpponentQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<IReadOnlyList<MatchupSummaryDto>> result = await _preparationService.GetAgainstAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Cherche des champions par leur nom.</summary>
    /// <param name="search">Le texte tapé, sans souci de casse ni d'accents ; vide pour tous les champions.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les champions trouvés, ceux dont le nom commence par le texte en premier.</returns>
    [HttpGet("champions")]
    [EndpointSummary("Rechercher un champion")]
    [EndpointDescription("Noms français de Data Dragon.")]
    [ProducesResponseType<IReadOnlyList<ChampionDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ChampionDto>>> SearchChampionsAsync([FromQuery] string? search, CancellationToken ct)
    {
        return Ok(await _matchupService.SearchChampionsAsync(search, ct));
    }
}
