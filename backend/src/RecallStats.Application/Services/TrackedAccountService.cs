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
    private readonly IRiotAccountClient _riotAccountClient;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec le stockage du compte, l'accès à Riot et l'horloge.</summary>
    /// <param name="repository">Le stockage du compte suivi.</param>
    /// <param name="riotAccountClient">La recherche de comptes chez Riot.</param>
    /// <param name="timeProvider">L'horloge, pour dater la déclaration.</param>
    public TrackedAccountService(ITrackedAccountRepository repository, IRiotAccountClient riotAccountClient, TimeProvider timeProvider)
    {
        _repository = repository;
        _riotAccountClient = riotAccountClient;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<TrackedAccountDto>> GetAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _repository.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        return ToDto(account);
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
        await _repository.ReplaceAsync(account, ct);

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
