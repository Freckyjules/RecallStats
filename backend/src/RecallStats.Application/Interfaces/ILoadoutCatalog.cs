using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Runes principales et sorts d'invocateur du jeu, avec leur nom français et leur icône.</summary>
public interface ILoadoutCatalog
{
    /// <summary>Donne toutes les runes, par numéro Riot.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les runes ; vide si la liste n'a pas pu être chargée.</returns>
    Task<IReadOnlyDictionary<int, IconDto>> GetRunesAsync(CancellationToken ct);

    /// <summary>Donne tous les sorts d'invocateur, par numéro Riot.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les sorts ; vide si la liste n'a pas pu être chargée.</returns>
    Task<IReadOnlyDictionary<int, IconDto>> GetSummonerSpellsAsync(CancellationToken ct);
}
