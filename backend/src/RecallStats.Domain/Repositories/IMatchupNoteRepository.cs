using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès aux notes de matchup ; chaque lecture est limitée à un compte.</summary>
public interface IMatchupNoteRepository
{
    /// <summary>Lit les notes d'un compte sur un matchup, de la plus récente à la plus ancienne.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="championId">Champion du joueur, sans tenir compte de la casse.</param>
    /// <param name="opponentId">Champion adverse, sans tenir compte de la casse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les notes du matchup.</returns>
    Task<IReadOnlyList<MatchupNote>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct);

    /// <summary>Lit toutes les notes d'un compte.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les notes, sans ordre particulier.</returns>
    Task<IReadOnlyList<MatchupNote>> GetAllAsync(string puuid, CancellationToken ct);

    /// <summary>Lit les notes écrites sur des parties.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="matchIds">Les parties.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les notes trouvées, une au plus par partie.</returns>
    Task<IReadOnlyList<MatchupNote>> GetByMatchesAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct);

    /// <summary>Lit une note d'un compte.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="id">La note.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La note, ou <c>null</c> si elle n'existe pas ou appartient à un autre compte.</returns>
    Task<MatchupNote?> FindAsync(string puuid, int id, CancellationToken ct);

    /// <summary>Enregistre une nouvelle note.</summary>
    /// <param name="note">La note, dont l'identifiant est rempli à l'enregistrement.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task AddAsync(MatchupNote note, CancellationToken ct);

    /// <summary>Remplace le texte d'une note.</summary>
    /// <param name="id">La note.</param>
    /// <param name="text">Le nouveau texte.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task UpdateTextAsync(int id, string text, CancellationToken ct);

    /// <summary>Supprime une note.</summary>
    /// <param name="id">La note.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task DeleteAsync(int id, CancellationToken ct);
}
