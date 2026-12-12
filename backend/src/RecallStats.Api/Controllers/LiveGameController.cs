using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée de la partie en cours du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/live-game")]
[Produces("application/json")]
public class LiveGameController : ControllerBase
{
    private readonly ILiveGameService _liveGameService;

    /// <summary>Initialise le contrôleur avec le service de la partie en cours.</summary>
    /// <param name="liveGameService">Le service applicatif de la partie en cours.</param>
    public LiveGameController(ILiveGameService liveGameService)
    {
        _liveGameService = liveGameService;
    }

    /// <summary>Renvoie la situation du compte suivi dans le jeu.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec la situation, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Partie en cours")]
    [EndpointDescription("Situation connue d'après la dernière partie envoyée par l'application PC ; à rappeler toutes les quelques secondes. Annonce aussi la partie qui vient de se terminer (notePrompt).")]
    [ProducesResponseType<LiveGameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LiveGameDto>> GetAsync(CancellationToken ct)
    {
        Result<LiveGameDto> result = await _liveGameService.GetAsync(ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Reçoit la partie que l'application PC vient de lire dans le jeu.</summary>
    /// <param name="game">La partie lue.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>200 avec la situation, 400 si la partie est illisible, 404 si aucun compte n'est suivi.</returns>
    [HttpPost("observation")]
    [EndpointSummary("Envoyer la partie lue dans le jeu")]
    [EndpointDescription("Appelé par l'application PC toutes les quelques secondes tant qu'une partie est ouverte ; sans nouvelles, la partie est annoncée terminée.")]
    [ProducesResponseType<LiveGameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LiveGameDto>> ObserveAsync([FromBody] LiveClientGameDto game, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<LiveGameDto> result = await _liveGameService.ObserveAsync(game, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Choisit ou corrige l'adversaire de la partie en cours.</summary>
    /// <param name="request">Le champion ennemi, et le rôle si le jeu ne le donne pas.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec le nouveau matchup, <c>400</c> si le champion n'est pas un ennemi ou si le rôle manque, <c>404</c> si aucun compte n'est suivi, <c>409</c> sans partie en cours.</returns>
    [HttpPut("opponent")]
    [EndpointSummary("Choisir son adversaire")]
    [EndpointDescription("Le choix l'emporte sur l'adversaire du même rôle jusqu'à la fin de la partie.")]
    [ProducesResponseType<LiveGameDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LiveGameDto>> ChooseOpponentAsync([FromBody] ChooseOpponentRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<LiveGameDto> result = await _liveGameService.ChooseOpponentAsync(request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Écarte la proposition d'écrire une note sur la partie terminée.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>204</c> dans tous les cas.</returns>
    [HttpDelete("note-prompt")]
    [EndpointSummary("Ignorer la proposition de note")]
    [EndpointDescription("Une note pourra toujours être écrite plus tard, depuis la liste des dernières parties.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DismissNotePromptAsync(CancellationToken ct)
    {
        await _liveGameService.DismissNotePromptAsync(ct);
        return NoContent();
    }
}
