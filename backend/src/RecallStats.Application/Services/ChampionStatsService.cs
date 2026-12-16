using System.Globalization;
using Microsoft.Extensions.Options;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage des statistiques par champion.</summary>
public class ChampionStatsService : IChampionStatsService
{
    private static readonly StringComparer _frenchOrder = StringComparer.Create(CultureInfo.GetCultureInfo("fr-FR"), ignoreCase: true);

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IPlayedMatchRepository _matches;
    private readonly IChampionCatalog _champions;
    private readonly SeasonOptions _season;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages, les champions, la saison et l'horloge.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="season">La saison en cours.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    public ChampionStatsService(
        IRequestedPlayer requestedPlayer,
        IPlayedMatchRepository matches,
        IChampionCatalog champions,
        IOptions<SeasonOptions> season,
        TimeProvider timeProvider)
    {
        _requestedPlayer = requestedPlayer;
        _matches = matches;
        _champions = champions;
        _season = season.Value;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<ChampionStatsDto>> GetAsync(ChampionStatsQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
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

        List<ChampionStatsRowDto> rows = new List<ChampionStatsRowDto>();
        // Riot n'écrit pas toujours un identifiant avec la même casse d'une API à l'autre (FiddleSticks, Fiddlesticks).
        foreach (IGrouping<string, PlayedMatch> played in matches.Where(m => !m.IsRemake).GroupBy(m => m.ChampionName, StringComparer.OrdinalIgnoreCase))
        {
            int games = played.Count();
            int wins = played.Count(m => m.Win);
            rows.Add(new ChampionStatsRowDto
            {
                Champion = await _champions.GetAsync(played.Key, ct),
                Games = games,
                Wins = wins,
                Losses = games - wins,
                WinRate = PlayedMatches.WinRate(wins, games)
            });
        }

        return new ChampionStatsDto
        {
            Queue = query.Queue,
            Period = query.Period,
            Champions = rows
                .OrderByDescending(r => r.Games)
                .ThenByDescending(r => r.WinRate)
                .ThenBy(r => r.Champion.Name, _frenchOrder)
                .ToList()
        };
    }
}
