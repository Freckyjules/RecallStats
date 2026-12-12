using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Lecture de la partie ouverte dans League of Legends sur cette machine.</summary>
public interface ILiveClient
{
    /// <summary>Lit la partie ouverte dans le jeu.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La partie, ou <c>null</c> si le jeu est fermé, en sélection des champions ou en cours de chargement.</returns>
    Task<LiveClientGameDto?> GetGameAsync(CancellationToken ct);
}
