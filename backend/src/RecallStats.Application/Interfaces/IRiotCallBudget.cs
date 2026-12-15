namespace RecallStats.Application.Interfaces;

/// <summary>Appels que Riot accepte encore, pour que les lectures de fond ne prennent jamais la place de celles des joueurs suivis.</summary>
public interface IRiotCallBudget
{
    /// <summary>Indique si une lecture de fond peut chercher d'autres parties.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <returns><c>true</c> s'il reste assez d'appels, sans toucher à ceux gardés pour <see cref="CanReadItems"/>.</returns>
    bool CanSearchMatches(string region);

    /// <summary>Indique si la lecture de toutes les parties des joueurs Master et plus peut avancer.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <returns><c>true</c> s'il reste assez d'appels, à part égale avec la recherche des spécialistes et sans toucher à ceux gardés pour les objets.</returns>
    bool CanSweepMatches(string region);

    /// <summary>Indique si une lecture de fond peut lire les objets d'une partie déjà trouvée, ce qui la fait apparaître à l'écran.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <returns><c>true</c> s'il reste assez d'appels.</returns>
    bool CanReadItems(string region);

    /// <summary>Indique si une lecture de fond peut demander un classement ou les champions d'un joueur.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <returns><c>true</c> s'il reste assez d'appels.</returns>
    bool CanReadPlayers(string region);
}
