using RecallStats.Application.Common;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage du compte suivi, celui que l'appareil affiche, et de la liste des joueurs suivis.</summary>
public interface ITrackedAccountService
{
    /// <summary>Lit le compte affiché par l'appareil.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le compte suivi, ou l'erreur <c>TrackedAccount.NoneTracked</c>.</returns>
    Task<Result<TrackedAccountDto>> GetAsync(CancellationToken ct);

    /// <summary>Liste les joueurs suivis : tous les comptes déjà déclarés, par ordre alphabétique.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs suivis.</returns>
    Task<IReadOnlyList<TrackedAccountDto>> GetAllAsync(CancellationToken ct);

    /// <summary>Ajoute un compte aux joueurs suivis à partir d'un Riot ID et d'un serveur ; c'est l'appareil qui retient ensuite de l'afficher.</summary>
    /// <param name="request">Le Riot ID et le serveur saisis.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le compte, avec son nom officiel chez Riot, ou une erreur.</returns>
    Task<Result<TrackedAccountDto>> TrackAsync(TrackAccountRequestDto request, CancellationToken ct);

    /// <summary>Liste les serveurs proposés, le serveur par défaut en premier.</summary>
    /// <returns>Les serveurs proposés.</returns>
    IReadOnlyList<RegionDto> GetRegions();
}
