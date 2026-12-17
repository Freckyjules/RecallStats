using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès aux débriefs de partie ; chaque lecture est limitée à un compte.</summary>
public interface IGameDebriefRepository
{
    /// <summary>Lit les débriefs d'un compte sur un matchup, du plus récent au plus ancien.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="championId">Champion du joueur, sans tenir compte de la casse.</param>
    /// <param name="opponentId">Champion adverse, sans tenir compte de la casse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les débriefs du matchup.</returns>
    Task<IReadOnlyList<GameDebrief>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct);

    /// <summary>Lit le débrief d'une partie.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="matchId">La partie.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le débrief, ou <c>null</c> s'il n'a pas été enregistré.</returns>
    Task<GameDebrief?> FindAsync(string puuid, string matchId, CancellationToken ct);

    /// <summary>Enregistre un nouveau débrief.</summary>
    /// <param name="debrief">Le débrief, dont l'identifiant est rempli à l'enregistrement.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task AddAsync(GameDebrief debrief, CancellationToken ct);
}
