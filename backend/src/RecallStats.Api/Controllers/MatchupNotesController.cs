using Microsoft.AspNetCore.Mvc;
using RecallStats.Api.Extensions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.Controllers;

/// <summary>Points d'entrée des notes de matchup du compte suivi.</summary>
/// <remarks>Pas d'authentification : l'API ne sert que l'application desktop, sur la machine du joueur.</remarks>
[ApiController]
[Route("api/matchup-notes")]
[Produces("application/json")]
public class MatchupNotesController : ControllerBase
{
    private readonly IMatchupNoteService _noteService;

    /// <summary>Initialise le contrôleur avec le service des notes.</summary>
    /// <param name="noteService">Le service applicatif des notes.</param>
    public MatchupNotesController(IMatchupNoteService noteService)
    {
        _noteService = noteService;
    }

    /// <summary>Liste les notes d'un matchup dans un rôle.</summary>
    /// <param name="query">Le matchup et le rôle.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les notes, <c>400</c> si la demande est incomplète, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet]
    [EndpointSummary("Notes d'un matchup")]
    [EndpointDescription("De la plus récente à la plus ancienne, pour le compte suivi uniquement.")]
    [ProducesResponseType<IReadOnlyList<MatchupNoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<MatchupNoteDto>>> GetAsync([FromQuery] MatchupQueryDto query, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<IReadOnlyList<MatchupNoteDto>> result = await _noteService.GetAsync(query, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Écrit la note d'une partie terminée.</summary>
    /// <param name="request">La partie et le texte.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec la note, <c>400</c> si elle est vide ou si l'adversaire est inconnu, <c>404</c> si la partie est inconnue, <c>409</c> si la partie a déjà une note.</returns>
    [HttpPost]
    [EndpointSummary("Écrire une note sur une partie")]
    [EndpointDescription("Une seule note par partie, datée de la partie et marquée de son résultat.")]
    [ProducesResponseType<MatchupNoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MatchupNoteDto>> AddForMatchAsync([FromBody] AddMatchNoteRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<MatchupNoteDto> result = await _noteService.AddForMatchAsync(request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Écrit une note libre sur un matchup, hors partie.</summary>
    /// <param name="request">Le matchup, le rôle et le texte.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec la note, <c>400</c> si elle est vide ou si un champion n'existe pas, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpPost("free")]
    [EndpointSummary("Écrire une note libre")]
    [EndpointDescription("Datée du jour, sans partie ni résultat ; un matchup peut en avoir plusieurs.")]
    [ProducesResponseType<MatchupNoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MatchupNoteDto>> AddFreeAsync([FromBody] AddFreeNoteRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<MatchupNoteDto> result = await _noteService.AddFreeAsync(request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Remplace le texte d'une note.</summary>
    /// <param name="id">La note.</param>
    /// <param name="request">Le nouveau texte.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec la note, <c>400</c> si le texte est vide, <c>404</c> si la note n'existe pas.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Modifier une note")]
    [EndpointDescription("La date et le résultat ne changent pas.")]
    [ProducesResponseType<MatchupNoteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MatchupNoteDto>> EditAsync(int id, [FromBody] EditNoteRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Result<MatchupNoteDto> result = await _noteService.EditAsync(id, request, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>Supprime une note, une fois la suppression confirmée.</summary>
    /// <param name="id">La note.</param>
    /// <param name="confirmed">Le joueur a confirmé.</param>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>204</c> une fois supprimée, <c>404</c> si elle n'existe pas, <c>409</c> avec la question à poser tant que ce n'est pas confirmé.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Supprimer une note")]
    [EndpointDescription("Sans confirmed=true, rien n'est supprimé et la réponse demande une confirmation (MatchupNote.ConfirmationRequired).")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> DeleteAsync(int id, [FromQuery] bool confirmed, CancellationToken ct)
    {
        Result result = await _noteService.DeleteAsync(id, confirmed, ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return NoContent();
    }

    /// <summary>Liste les dernières parties, avec leur note éventuelle.</summary>
    /// <param name="ct">Jeton d'annulation de la requête.</param>
    /// <returns><c>200</c> avec les parties, <c>404</c> si aucun compte n'est suivi.</returns>
    [HttpGet("recent-games")]
    [EndpointSummary("Dernières parties")]
    [EndpointDescription("Les dix dernières parties qui ont un adversaire de lane, remakes exclus.")]
    [ProducesResponseType<IReadOnlyList<RecentGameDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<RecentGameDto>>> GetRecentGamesAsync(CancellationToken ct)
    {
        Result<IReadOnlyList<RecentGameDto>> result = await _noteService.GetRecentGamesAsync(ct);
        if (result.IsFailure)
        {
            return this.ToProblem(result.Error);
        }

        return Ok(result.Value);
    }
}
