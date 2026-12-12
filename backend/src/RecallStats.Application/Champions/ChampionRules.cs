using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Application.Champions;

/// <summary>Vérification des champions reçus de l'écran.</summary>
public static class ChampionRules
{
    /// <summary>Vérifie que des champions existent.</summary>
    /// <param name="catalog">La liste des champions.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <param name="championIds">Les identifiants à vérifier.</param>
    /// <returns><c>true</c> s'ils existent tous, ou si la liste n'a pas pu être chargée : une panne de Data Dragon ne doit pas bloquer les notes.</returns>
    public static async Task<bool> ExistAsync(IChampionCatalog catalog, CancellationToken ct, params string[] championIds)
    {
        IReadOnlyList<ChampionDto> champions = await catalog.GetAllAsync(ct);
        return champions.Count == 0 || championIds.All(id => champions.Any(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase)));
    }
}
