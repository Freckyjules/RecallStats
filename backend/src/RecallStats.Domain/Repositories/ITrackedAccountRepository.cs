using RecallStats.Domain.Entities;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès aux joueurs suivis ; un seul est affiché à la fois : le compte suivi.</summary>
public interface ITrackedAccountRepository
{
    /// <summary>Lit le compte affiché.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le compte suivi, ou <c>null</c> si aucun compte n'a encore été déclaré.</returns>
    Task<TrackedAccount?> GetAsync(CancellationToken ct);

    /// <summary>Lit tous les joueurs suivis, dans l'ordre où ils ont été déclarés.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs suivis, compte affiché compris.</returns>
    Task<IReadOnlyList<TrackedAccount>> GetAllAsync(CancellationToken ct);

    /// <summary>Affiche un compte, en l'ajoutant aux joueurs suivis s'il n'y est pas encore ; le précédent reste suivi.</summary>
    /// <param name="account">Le compte à afficher.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task SetCurrentAsync(TrackedAccount account, CancellationToken ct);

    /// <summary>Donne un nouveau PUUID à un joueur suivi, avec tout son historique : parties, rang et notes.</summary>
    /// <param name="previousPuuid">Le PUUID connu, que Riot ne reconnaît plus.</param>
    /// <param name="newPuuid">Le PUUID actuel du même joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task ChangePuuidAsync(string previousPuuid, string newPuuid, CancellationToken ct);
}
