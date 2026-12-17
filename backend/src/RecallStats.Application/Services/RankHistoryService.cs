using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage de l'évolution du rang : courbe par partie ou par jour.</summary>
public class RankHistoryService : IRankHistoryService
{
    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IRankSnapshotRepository _snapshots;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages et l'horloge.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="snapshots">L'historique des relevés de rang.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    public RankHistoryService(IRequestedPlayer requestedPlayer, IRankSnapshotRepository snapshots, TimeProvider timeProvider)
    {
        _requestedPlayer = requestedPlayer;
        _snapshots = snapshots;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<RankHistoryDto>> GetAsync(RankHistoryQueryDto query, CancellationToken ct)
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

        (DateTimeOffset From, DateTimeOffset To)? interval = StatsPeriodRange.Interval(query.Period, query.From, query.To, _timeProvider);
        IReadOnlyList<RankSnapshot> snapshots = await _snapshots.GetAsync(account.Puuid, query.Queue, interval?.From, interval?.To, ct);
        DateTimeOffset? firstRecordedAt = await _snapshots.GetFirstRecordedAtAsync(account.Puuid, query.Queue, ct);

        IEnumerable<RankSnapshot> kept = query.View == RankHistoryView.PerDay
            ? snapshots.GroupBy(s => LocalDate(s.RecordedAt)).Select(day => day.Last())
            : snapshots;

        RankHistoryDto history = new RankHistoryDto
        {
            Queue = query.Queue,
            View = query.View,
            Period = query.Period,
            HistoryStart = firstRecordedAt is null ? null : LocalDate(firstRecordedAt.Value)
        };

        RankPointDto? previous = null;
        foreach (RankSnapshot snapshot in kept)
        {
            RankPointDto point = ToPoint(snapshot, query.View, previous);
            if (previous is not null && query.View == RankHistoryView.PerDay)
            {
                AddDaysWithoutGame(history.Points, previous, point.Date);
            }

            history.Points.Add(point);
            previous = point;
        }

        if (history.Points.Count > 0)
        {
            history.Axis = RankScores.AxisMarks(history.Points.Min(p => p.Score), history.Points.Max(p => p.Score));
        }

        return history;
    }

    private RankPointDto ToPoint(RankSnapshot snapshot, RankHistoryView view, RankPointDto? previous)
    {
        int score = RankScores.Score(snapshot.Tier, snapshot.Division, snapshot.LeaguePoints);
        bool perGame = view == RankHistoryView.PerGame;
        return new RankPointDto
        {
            RecordedAt = snapshot.RecordedAt,
            Date = LocalDate(snapshot.RecordedAt),
            RankLabel = RankLabels.Rank(snapshot.Tier, snapshot.Division),
            LeaguePoints = snapshot.LeaguePoints,
            Score = score,
            LeaguePointsChange = previous is null ? null : score - previous.Score,
            Win = perGame ? snapshot.Win : null,
            ChampionName = perGame ? snapshot.ChampionName : null
        };
    }

    // Le rang ne bouge pas sans partie : chaque jour creux reprend celui de la veille, pour que l'axe suive le calendrier
    // et qu'une montée apparaisse le jour où elle a eu lieu, pas en pente sur toute la pause.
    private static void AddDaysWithoutGame(List<RankPointDto> points, RankPointDto previous, DateOnly nextPlayedDay)
    {
        for (DateOnly day = previous.Date.AddDays(1); day < nextPlayedDay; day = day.AddDays(1))
        {
            points.Add(new RankPointDto
            {
                RecordedAt = previous.RecordedAt,
                Date = day,
                RankLabel = previous.RankLabel,
                LeaguePoints = previous.LeaguePoints,
                Score = previous.Score,
                LeaguePointsChange = null,
                Played = false
            });
        }
    }

    private DateOnly LocalDate(DateTimeOffset moment) => StatsPeriodRange.LocalDate(moment, _timeProvider);
}
