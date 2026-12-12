using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Liste des champions, avec leur nom français et leur portrait.</summary>
public interface IChampionCatalog
{
    /// <summary>Liste tous les champions, par ordre alphabétique.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les champions ; vide si la liste n'a pas pu être chargée.</returns>
    Task<IReadOnlyList<ChampionDto>> GetAllAsync(CancellationToken ct);

    /// <summary>Retrouve un champion par son identifiant Riot, sans tenir compte de la casse.</summary>
    /// <param name="championId">Identifiant Riot (ex. <c>Ahri</c>).</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le champion ; à défaut, un champion qui porte l'identifiant comme nom, sans portrait.</returns>
    Task<ChampionDto> GetAsync(string championId, CancellationToken ct);
}
