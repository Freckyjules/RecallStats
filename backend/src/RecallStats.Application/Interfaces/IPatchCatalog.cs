namespace RecallStats.Application.Interfaces;

/// <summary>Liste des patchs du jeu.</summary>
public interface IPatchCatalog
{
    /// <summary>Donne les derniers patchs.</summary>
    /// <param name="count">Nombre de patchs voulus, celui en cours compris.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les patchs, du plus récent au plus ancien (ex. <c>16.24</c>) ; vide si la liste est indisponible.</returns>
    Task<IReadOnlyList<string>> GetRecentAsync(int count, CancellationToken ct);
}
