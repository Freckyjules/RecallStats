namespace RecallStats.Application.Interfaces;

/// <summary>Recensement des meilleurs joueurs et de leurs champions de prédilection.</summary>
public interface ITopPlayerSurveyService
{
    /// <summary>Avance le recensement d'un serveur : le classement s'il est trop vieux, sinon les champions de quelques joueurs.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns><c>false</c> s'il n'y a rien à faire pour l'instant.</returns>
    /// <exception cref="Common.ExternalServiceUnavailableException">Riot ne répond pas ; ce qui a été lu avant est gardé.</exception>
    Task<bool> SurveyNextAsync(string region, CancellationToken ct);
}
