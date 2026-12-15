using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Interfaces;

/// <summary>Objets des meilleurs joueurs sur un matchup.</summary>
public interface ITopPlayerItemsService
{
    /// <summary>Demande la recherche des parties d'un matchup, ou la prolonge, et donne les objets de celles déjà trouvées.</summary>
    /// <param name="query">Les deux champions et le rôle.</param>
    /// <param name="source">Les joueurs dont on veut les objets.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les objets et l'avancement, ou une erreur si un champion n'existe pas.</returns>
    Task<Result<TopPlayerItemsDto>> SearchAsync(MatchupQueryDto query, TopPlayerSource source, CancellationToken ct);
}
