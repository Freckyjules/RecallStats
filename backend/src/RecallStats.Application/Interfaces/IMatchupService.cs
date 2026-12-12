using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Interfaces;

/// <summary>Description d'un matchup, en partie comme hors partie.</summary>
public interface IMatchupService
{
    /// <summary>Décrit un matchup avec l'historique d'un compte : mêmes champions, même rôle, toutes files confondues, remakes exclus.</summary>
    /// <param name="puuid">Le compte.</param>
    /// <param name="championId">Champion du joueur.</param>
    /// <param name="opponentId">Champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le matchup, calculé sur les parties gardées en local.</returns>
    Task<MatchupDto> DescribeAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct);
}
