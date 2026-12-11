using RecallStats.Domain.Entities;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès au compte suivi ; un seul compte est suivi à la fois.</summary>
public interface ITrackedAccountRepository
{
    /// <summary>Lit le compte actuellement suivi.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le compte suivi, ou <c>null</c> si aucun compte n'a encore été déclaré.</returns>
    Task<TrackedAccount?> GetAsync(CancellationToken ct);

    /// <summary>Enregistre un compte comme compte suivi, à la place du précédent.</summary>
    /// <param name="account">Le nouveau compte suivi.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task ReplaceAsync(TrackedAccount account, CancellationToken ct);
}
