using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage du compte suivi.</summary>
public class TrackedAccountService : ITrackedAccountService
{
    private const char RiotIdSeparator = '#';

    private readonly ITrackedAccountRepository _repository;
    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IRiotAccountClient _riotAccountClient;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec les joueurs suivis, le joueur demandé, l'accès à Riot et l'horloge.</summary>
    /// <param name="repository">Le stockage des joueurs suivis.</param>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="riotAccountClient">La recherche de comptes chez Riot.</param>
    /// <param name="timeProvider">L'horloge, pour dater la déclaration.</param>
    public TrackedAccountService(
        ITrackedAccountRepository repository,
        IRequestedPlayer requestedPlayer,
        IRiotAccountClient riotAccountClient,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _requestedPlayer = requestedPlayer;
        _riotAccountClient = riotAccountClient;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<TrackedAccountDto>> GetAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        return ToDto(account);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TrackedAccountDto>> GetAllAsync(CancellationToken ct)
    {
        IReadOnlyList<TrackedAccount> accounts = await _repository.GetAllAsync(ct);
        return accounts.Select(ToDto).OrderBy(a => a.RiotId, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    /// <inheritdoc />
    public async Task<Result<TrackedAccountDto>> TrackAsync(TrackAccountRequestDto request, CancellationToken ct)
    {
        string? region = SupportedRegions.Normalize(request.Region);
        if (region is null)
        {
            return TrackedAccountErrors.UnknownRegion;
        }

        // Un Riot ID mal formé ne correspond à aucun joueur : même message qu'un Riot ID inconnu, sans appeler Riot.
        string[] parts = request.RiotId.Trim().Split(RiotIdSeparator);
        if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        {
            return TrackedAccountErrors.PlayerNotFound;
        }

        RiotAccountDto? riotAccount = await _riotAccountClient.FindLeagueAccountAsync(parts[0].Trim(), parts[1].Trim(), region, ct);
        if (riotAccount is null)
        {
            return TrackedAccountErrors.PlayerNotFound;
        }

        TrackedAccount account = new TrackedAccount
        {
            Puuid = riotAccount.Puuid,
            GameName = riotAccount.GameName,
            TagLine = riotAccount.TagLine,
            Region = region,
            TrackedAt = _timeProvider.GetUtcNow()
        };

        // Même joueur, autre PUUID : la clé Riot a changé. Son historique suit, au lieu de repartir de zéro.
        IReadOnlyList<TrackedAccount> known = await _repository.GetAllAsync(ct);
        TrackedAccount? previous = known.FirstOrDefault(a =>
            a.Puuid != account.Puuid && a.Region == region && string.Equals(a.RiotId, account.RiotId, StringComparison.OrdinalIgnoreCase));
        if (previous is not null)
        {
            await _repository.ChangePuuidAsync(previous.Puuid, account.Puuid, ct);
        }

        await _repository.SaveAsync(account, ct);

        return ToDto(account);
    }

    /// <inheritdoc />
    public IReadOnlyList<RegionDto> GetRegions() => SupportedRegions.All;

    private static TrackedAccountDto ToDto(TrackedAccount account)
    {
        return new TrackedAccountDto
        {
            RiotId = account.RiotId,
            GameName = account.GameName,
            TagLine = account.TagLine,
            Region = account.Region
        };
    }
}
