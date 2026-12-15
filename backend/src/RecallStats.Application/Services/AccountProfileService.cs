using Microsoft.Extensions.Logging;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Profil de la carte du compte suivi, mêlant les données de Riot et celles gardées en local.</summary>
public class AccountProfileService : IAccountProfileService
{
    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IRiotAccountClient _riotAccountClient;
    private readonly IProfileIconCatalog _profileIcons;
    private readonly IPlayedMatchRepository _matches;
    private readonly IMatchupNoteRepository _notes;
    private readonly IChampionCatalog _champions;
    private readonly ILogger<AccountProfileService> _logger;

    /// <summary>Initialise le service avec le joueur demandé, Riot, les images et les données locales.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="riotAccountClient">La lecture du profil d'invocateur chez Riot.</param>
    /// <param name="profileIcons">Les images des icônes de profil.</param>
    /// <param name="matches">Les parties enregistrées.</param>
    /// <param name="notes">Les notes de matchup.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="logger">Le journal.</param>
    public AccountProfileService(
        IRequestedPlayer requestedPlayer,
        IRiotAccountClient riotAccountClient,
        IProfileIconCatalog profileIcons,
        IPlayedMatchRepository matches,
        IMatchupNoteRepository notes,
        IChampionCatalog champions,
        ILogger<AccountProfileService> logger)
    {
        _requestedPlayer = requestedPlayer;
        _riotAccountClient = riotAccountClient;
        _profileIcons = profileIcons;
        _matches = matches;
        _notes = notes;
        _champions = champions;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<AccountProfileDto>> GetAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        AccountProfileDto profile = new AccountProfileDto
        {
            TrackedSince = account.TrackedAt,
            GamesCount = await _matches.CountAsync(account.Puuid, ct),
            NotesCount = (await _notes.GetAllAsync(account.Puuid, ct)).Count
        };

        string? championId = await _matches.GetMostPlayedChampionAsync(account.Puuid, ct);
        if (championId is not null)
        {
            profile.BannerChampion = await _champions.GetAsync(championId, ct);
        }

        RiotSummonerDto? summoner = await FindSummonerAsync(account, ct);
        if (summoner is not null)
        {
            profile.SummonerLevel = summoner.SummonerLevel;
            profile.ProfileIconUrl = await _profileIcons.GetUrlAsync(summoner.ProfileIconId, ct);
        }

        return profile;
    }

    private async Task<RiotSummonerDto?> FindSummonerAsync(TrackedAccount account, CancellationToken ct)
    {
        // L'icône n'est qu'une décoration : sans Riot, la carte s'affiche quand même avec l'historique local.
        try
        {
            return await _riotAccountClient.GetSummonerAsync(account.Puuid, account.Region, ct);
        }
        catch (ExternalServiceUnavailableException ex)
        {
            _logger.LogWarning(ex, "Icône de profil indisponible pour {RiotId}", account.RiotId);
            return null;
        }
    }
}
