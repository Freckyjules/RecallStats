using RecallStats.Domain.Entities;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès aux joueurs suivis : tous les comptes déjà déclarés.</summary>
public interface ITrackedAccountRepository
{
    /// <summary>Lit tous les joueurs suivis, dans l'ordre où ils ont été déclarés.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs suivis.</returns>
    Task<IReadOnlyList<TrackedAccount>> GetAllAsync(CancellationToken ct);

    /// <summary>Ajoute un compte aux joueurs suivis, ou met à jour son nom et son serveur s'il y est déjà.</summary>
    /// <param name="account">Le compte déclaré.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task SaveAsync(TrackedAccount account, CancellationToken ct);

    /// <summary>Donne un nouveau PUUID à un joueur suivi, avec tout son historique : parties, rang et notes.</summary>
    /// <param name="previousPuuid">Le PUUID connu, que Riot ne reconnaît plus.</param>
    /// <param name="newPuuid">Le PUUID actuel du même joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task ChangePuuidAsync(string previousPuuid, string newPuuid, CancellationToken ct);
}
