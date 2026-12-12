using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage de la partie en cours.</summary>
public interface ILiveGameService
{
    /// <summary>Prend en compte la partie que l'application PC vient de lire dans le jeu ; à rappeler toutes les quelques secondes.</summary>
    /// <param name="game">La partie lue.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La situation, ou une erreur si aucun compte n'est suivi.</returns>
    Task<Result<LiveGameDto>> ObserveAsync(LiveClientGameDto game, CancellationToken ct);

    /// <summary>Dit où en est le compte suivi d'après les dernières nouvelles du jeu, sans en apporter de nouvelles.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La situation, ou une erreur si aucun compte n'est suivi.</returns>
    Task<Result<LiveGameDto>> GetAsync(CancellationToken ct);

    /// <summary>Choisit ou corrige l'adversaire de la partie en cours ; le choix vaut jusqu'à la fin de la partie.</summary>
    /// <param name="request">Le champion ennemi, et le rôle si le jeu ne le donne pas.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La situation avec le nouveau matchup, ou une erreur.</returns>
    Task<Result<LiveGameDto>> ChooseOpponentAsync(ChooseOpponentRequestDto request, CancellationToken ct);

    /// <summary>Écarte la proposition d'écrire une note sur la partie terminée.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    Task DismissNotePromptAsync(CancellationToken ct);
}
