namespace RecallStats.Application.Interfaces;

/// <summary>Lecture de toutes les parties Solo/Duo des joueurs Master et plus, pour le choix « Master + ».</summary>
public interface IMasterSweepService
{
    /// <summary>Avance d'un appel à Riot : la liste des parties du joueur suivant, ou l'une de ses parties.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns><c>false</c> s'il n'y a rien à faire pour l'instant.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas.</exception>
    Task<bool> SweepNextAsync(string region, CancellationToken ct);
}
