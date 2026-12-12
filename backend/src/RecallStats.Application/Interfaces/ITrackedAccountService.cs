using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage du compte suivi, celui qui est affiché, et de la liste des joueurs suivis.</summary>
public interface ITrackedAccountService
{
    /// <summary>Lit le compte actuellement suivi.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le compte suivi, ou l'erreur <c>TrackedAccount.NoneTracked</c>.</returns>
    Task<Result<TrackedAccountDto>> GetAsync(CancellationToken ct);

    /// <summary>Liste les joueurs suivis : tous les comptes déjà déclarés, par ordre alphabétique.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs suivis, compte affiché compris.</returns>
    Task<IReadOnlyList<TrackedAccountDto>> GetAllAsync(CancellationToken ct);

    /// <summary>Déclare le compte suivi à partir d'un Riot ID et d'un serveur ; le précédent reste parmi les joueurs suivis.</summary>
    /// <param name="request">Le Riot ID et le serveur saisis.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le nouveau compte suivi, ou une erreur ; en cas d'erreur, le compte précédent reste suivi.</returns>
    Task<Result<TrackedAccountDto>> TrackAsync(TrackAccountRequestDto request, CancellationToken ct);

    /// <summary>Liste les serveurs proposés, le serveur par défaut en premier.</summary>
    /// <returns>Les serveurs proposés.</returns>
    IReadOnlyList<RegionDto> GetRegions();
}
