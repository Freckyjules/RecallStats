using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage de la partie en cours.</summary>
public interface ILiveGameService
{
    /// <summary>Regarde le jeu et dit où en est le compte suivi ; à rappeler toutes les quelques secondes.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La situation, ou une erreur si aucun compte n'est suivi.</returns>
    Task<Result<LiveGameDto>> GetAsync(CancellationToken ct);

    /// <summary>Écarte la proposition d'écrire une note sur la partie terminée.</summary>
    void DismissNotePrompt();
}
