using RecallStats.Application.Interfaces;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Api.RequestedPlayers;

/// <summary>Lit le joueur affiché par l'appareil dans les en-têtes de la requête.</summary>
public class HeaderRequestedPlayer : IRequestedPlayer
{
    /// <summary>En-tête du Riot ID, encodé comme dans une adresse : un en-tête n'accepte pas les caractères accentués.</summary>
    public const string RiotIdHeader = "X-Player-Riot-Id";

    /// <summary>En-tête du code du serveur.</summary>
    public const string RegionHeader = "X-Player-Region";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITrackedAccountRepository _trackedAccounts;

    /// <summary>Initialise la lecture avec la requête en cours et les joueurs suivis.</summary>
    /// <param name="httpContextAccessor">L'accès à la requête en cours.</param>
    /// <param name="trackedAccounts">Les joueurs suivis.</param>
    public HeaderRequestedPlayer(IHttpContextAccessor httpContextAccessor, ITrackedAccountRepository trackedAccounts)
    {
        _httpContextAccessor = httpContextAccessor;
        _trackedAccounts = trackedAccounts;
    }

    /// <inheritdoc />
    public async Task<TrackedAccount?> GetAsync(CancellationToken ct)
    {
        IHeaderDictionary? headers = _httpContextAccessor.HttpContext?.Request.Headers;
        string riotId = Uri.UnescapeDataString(headers?[RiotIdHeader].ToString() ?? string.Empty);
        string region = headers?[RegionHeader].ToString() ?? string.Empty;
        if (riotId.Length == 0 || region.Length == 0)
        {
            return null;
        }

        // La comparaison se fait ici : SQLite ne sait ignorer la casse que des lettres sans accent.
        IReadOnlyList<TrackedAccount> accounts = await _trackedAccounts.GetAllAsync(ct);
        return accounts.FirstOrDefault(a =>
            string.Equals(a.RiotId, riotId, StringComparison.OrdinalIgnoreCase) && string.Equals(a.Region, region, StringComparison.OrdinalIgnoreCase));
    }
}
