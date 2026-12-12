using Microsoft.Extensions.Options;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage des statistiques par rôle.</summary>
public class RoleStatsService : IRoleStatsService
{
    private readonly ITrackedAccountRepository _trackedAccounts;
    private readonly IPlayedMatchRepository _matches;
    private readonly SeasonOptions _season;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages, la saison et l'horloge.</summary>
    /// <param name="trackedAccounts">Le stockage du compte suivi.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="season">La saison en cours.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    public RoleStatsService(ITrackedAccountRepository trackedAccounts, IPlayedMatchRepository matches, IOptions<SeasonOptions> season, TimeProvider timeProvider)
    {
        _trackedAccounts = trackedAccounts;
        _matches = matches;
        _season = season.Value;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<RoleStatsDto>> GetAsync(RoleStatsQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _trackedAccounts.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        Error periodError = StatsPeriodRange.Validate(query.Period, query.From, query.To);
        if (periodError != Error.None)
        {
            return periodError;
        }

        (DateTimeOffset from, DateTimeOffset to) = StatsPeriodRange.IntervalWithSeason(query.Period, query.From, query.To, _season.Start, _timeProvider);
        IReadOnlyList<PlayedMatch> matches = await _matches.GetAsync(account.Puuid, query.Queue, from, to, ct);

        RoleStatsDto stats = new RoleStatsDto { Queue = query.Queue, Period = query.Period };
        foreach (LaneRole role in RoleLabels.All)
        {
            List<PlayedMatch> played = matches.Where(m => m.Role == role && !m.IsRemake).ToList();
            int wins = played.Count(m => m.Win);
            stats.Roles.Add(new RoleStatsRowDto
            {
                Role = role,
                RoleLabel = RoleLabels.Of(role),
                Games = played.Count,
                Wins = wins,
                WinRate = PlayedMatches.WinRate(wins, played.Count)
            });
        }

        return stats;
    }
}
