using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée du compte suivi : le joueur dont l'application affiche les statistiques.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/tracked-account")]
[Produces("application/json")]
public class TrackedAccountController : ControllerBase
{
    private readonly ITrackedAccountService _trackedAccountService;

    /// <summary>Initialise le contrôleur avec le service du compte suivi.</summary>
    /// <param name="trackedAccountService">Le service applicatif du compte suivi.</param>
    public TrackedAccountController(ITrackedAccountService trackedAccountService)
    {
        _trackedAccountService = trackedAccountService;
    }

    /// <summary>Renvoie le compte actuellement suivi.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le compte, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Compte suivi")]
    [EndpointDescription("Renvoie le compte déclaré par le joueur, retenu d'un lancement à l'autre.")]
    [ProducesResponseType<TrackedAccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackedAccountDto>> GetAsync(CancellationToken ct)
    {
        Result<TrackedAccountDto> result = await _trackedAccountService.GetAsync(ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Déclare le compte suivi, à la place du précédent.</summary>
    /// <param name="request">Le Riot ID et le serveur saisis.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le nouveau compte, <c>400</c> si la demande est invalide, <c>404</c> si aucun joueur ne correspond, <c>503</c> si Riot ne répond pas.</returns>
    [HttpPut]
    [EndpointSummary("Déclarer le compte suivi")]
    [EndpointDescription("Vérifie le Riot ID auprès de Riot sur le serveur choisi, puis l'affiche et l'ajoute aux joueurs suivis. En cas d'échec, le compte précédent reste suivi.")]
    [ProducesResponseType<TrackedAccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<TrackedAccountDto>> TrackAsync([FromBody] TrackAccountRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<TrackedAccountDto> result = await _trackedAccountService.TrackAsync(request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Liste les joueurs suivis, dont le rang est relevé automatiquement.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>200 avec les joueurs suivis, liste vide si aucun compte n'a été déclaré.</returns>
    [HttpGet("all")]
    [EndpointSummary("Joueurs suivis")]
    [EndpointDescription("Tous les comptes déjà déclarés, compte affiché compris ; leur rang est relevé automatiquement.")]
    [ProducesResponseType<IReadOnlyList<TrackedAccountDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrackedAccountDto>>> GetAllAsync(CancellationToken ct) => Ok(await _trackedAccountService.GetAllAsync(ct));

    /// <summary>Liste les serveurs proposés à la déclaration du compte.</summary>
    /// <returns><c>200</c> avec les serveurs, le serveur présélectionné marqué <c>isDefault</c>.</returns>
    [HttpGet("regions")]
    [EndpointSummary("Serveurs proposés")]
    [EndpointDescription("Liste les serveurs League of Legends ; EUW est présélectionné.")]
    [ProducesResponseType<IReadOnlyList<RegionDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<RegionDto>> GetRegions() => Ok(_trackedAccountService.GetRegions());
}
