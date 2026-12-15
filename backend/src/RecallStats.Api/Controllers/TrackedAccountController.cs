using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée du compte suivi : le joueur que l'appareil affiche, et la liste des joueurs suivis.</summary>
/// <remarks>Pas d'authentification : l'API est en accès libre (ADR 0011). L'appareil annonce son joueur dans les en-têtes de chaque requête.</remarks>
[ApiController]
[Route("api/tracked-account")]
[Produces("application/json")]
public class TrackedAccountController : ControllerBase
{
    private readonly ITrackedAccountService _trackedAccountService;
    private readonly IAccountProfileService _accountProfileService;

    /// <summary>Initialise le contrôleur avec les services du compte suivi et de son profil.</summary>
    /// <param name="trackedAccountService">Le service applicatif du compte suivi.</param>
    /// <param name="accountProfileService">Le service du profil affiché sur la carte du compte.</param>
    public TrackedAccountController(ITrackedAccountService trackedAccountService, IAccountProfileService accountProfileService)
    {
        _trackedAccountService = trackedAccountService;
        _accountProfileService = accountProfileService;
    }

    /// <summary>Renvoie le compte affiché par l'appareil.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le compte, <c>404</c> si l'appareil n'en annonce pas, ou s'il n'est pas suivi.</returns>
    [HttpGet]
    [EndpointSummary("Compte suivi")]
    [EndpointDescription("Renvoie le joueur annoncé par l'appareil dans les en-têtes X-Player-Riot-Id et X-Player-Region.")]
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

    /// <summary>Renvoie le profil du compte affiché par l'appareil, pour sa carte.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le profil, sans icône si Riot ne répond pas ; <c>404</c> si l'appareil n'annonce aucun compte suivi.</returns>
    [HttpGet("profile")]
    [EndpointSummary("Profil du compte suivi")]
    [EndpointDescription("Icône de profil et niveau lus chez Riot, champion le plus joué pour le bandeau, et historique gardé par l'application : date de suivi, parties et notes.")]
    [ProducesResponseType<AccountProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountProfileDto>> GetProfileAsync(CancellationToken ct)
    {
        Result<AccountProfileDto> result = await _accountProfileService.GetAsync(ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Vérifie un compte et l'ajoute aux joueurs suivis.</summary>
    /// <param name="request">Le Riot ID et le serveur saisis.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le nouveau compte, <c>400</c> si la demande est invalide, <c>404</c> si aucun joueur ne correspond, <c>503</c> si Riot ne répond pas.</returns>
    [HttpPut]
    [EndpointSummary("Déclarer le compte suivi")]
    [EndpointDescription("Vérifie le Riot ID auprès de Riot sur le serveur choisi, puis l'ajoute aux joueurs suivis. L'appareil retient lui-même le compte à afficher.")]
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
    [EndpointDescription("Tous les comptes déjà déclarés, communs à tous les appareils ; leur rang est relevé automatiquement.")]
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
