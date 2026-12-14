using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Liste des dernières parties du joueur affiché.</summary>
public interface IGameListService
{
    /// <summary>Donne les dernières parties enregistrées ; le détail qui manque est lu chez Riot, 10 parties au plus par demande.</summary>
    /// <param name="query">Le type de partie et le nombre voulu.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les parties, ou une erreur si aucun compte n'est suivi.</returns>
    Task<Result<GameListDto>> GetAsync(GameListQueryDto query, CancellationToken ct);
}
