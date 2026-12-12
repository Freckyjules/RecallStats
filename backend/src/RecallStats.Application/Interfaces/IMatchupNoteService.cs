using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage des notes de matchup du compte suivi.</summary>
public interface IMatchupNoteService
{
    /// <summary>Liste les notes d'un matchup, de la plus récente à la plus ancienne.</summary>
    /// <param name="query">Le matchup et le rôle.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les notes du compte suivi, ou une erreur si aucun compte n'est suivi.</returns>
    Task<Result<IReadOnlyList<MatchupNoteDto>>> GetAsync(MatchupQueryDto query, CancellationToken ct);

    /// <summary>Écrit la note d'une partie terminée.</summary>
    /// <param name="request">La partie et le texte.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La note enregistrée, ou une erreur (texte vide, partie inconnue, note déjà écrite).</returns>
    Task<Result<MatchupNoteDto>> AddForMatchAsync(AddMatchNoteRequestDto request, CancellationToken ct);

    /// <summary>Écrit une note libre sur un matchup, datée du moment présent.</summary>
    /// <param name="request">Le matchup, le rôle et le texte.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La note enregistrée, ou une erreur (texte vide, champion inconnu).</returns>
    Task<Result<MatchupNoteDto>> AddFreeAsync(AddFreeNoteRequestDto request, CancellationToken ct);

    /// <summary>Remplace le texte d'une note.</summary>
    /// <param name="id">La note.</param>
    /// <param name="request">Le nouveau texte.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La note modifiée, ou une erreur ; un texte vide laisse la note intacte.</returns>
    Task<Result<MatchupNoteDto>> EditAsync(int id, EditNoteRequestDto request, CancellationToken ct);

    /// <summary>Supprime une note, une fois la suppression confirmée.</summary>
    /// <param name="id">La note.</param>
    /// <param name="isConfirmed">Le joueur a confirmé.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Un succès, ou une erreur qui porte la question à poser tant que ce n'est pas confirmé.</returns>
    Task<Result> DeleteAsync(int id, bool isConfirmed, CancellationToken ct);

    /// <summary>Liste les dernières parties du compte suivi, avec leur note éventuelle.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties avec un adversaire de lane, de la plus récente à la plus ancienne.</returns>
    Task<Result<IReadOnlyList<RecentGameDto>>> GetRecentGamesAsync(CancellationToken ct);
}
