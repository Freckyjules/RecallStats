using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Repositories;

/// <summary>Accès à l'historique du rang enregistré par l'application.</summary>
public interface IRankSnapshotRepository
{
    /// <summary>Enregistre un relevé de rang.</summary>
    /// <param name="snapshot">Le relevé.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task AddAsync(RankSnapshot snapshot, CancellationToken ct);

    /// <summary>Remplace en une fois les relevés importés d'une file ; ceux de l'application restent.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">La file.</param>
    /// <param name="snapshots">Les nouveaux relevés importés de cette file.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    Task ReplaceImportedAsync(string puuid, RankedQueue queue, IReadOnlyList<RankSnapshot> snapshots, CancellationToken ct);

    /// <summary>Lit les relevés d'une file, du plus ancien au plus récent.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">La file.</param>
    /// <param name="from">Début de l'intervalle, inclus ; <c>null</c> pour tout l'historique.</param>
    /// <param name="to">Fin de l'intervalle, exclue ; <c>null</c> pour tout l'historique.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les relevés, triés par date.</returns>
    Task<IReadOnlyList<RankSnapshot>> GetAsync(string puuid, RankedQueue queue, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct);

    /// <summary>Date du tout premier relevé d'une file : le début de l'historique.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="queue">La file.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La date du premier relevé, ou <c>null</c> si aucun.</returns>
    Task<DateTimeOffset?> GetFirstRecordedAtAsync(string puuid, RankedQueue queue, CancellationToken ct);
}
