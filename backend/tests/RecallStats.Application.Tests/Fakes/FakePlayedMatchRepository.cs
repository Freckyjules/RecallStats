using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Parties classées déjà lues, en mémoire.</summary>
public class FakePlayedMatchRepository : IPlayedMatchRepository
{
    private readonly List<PlayedMatch> _matches;

    /// <summary>Toutes les parties stockées.</summary>
    public List<PlayedMatch> Matches
    {
        get { return _matches; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakePlayedMatchRepository()
    {
        _matches = new List<PlayedMatch>();
    }

    /// <inheritdoc />
    public Task<IReadOnlySet<string>> GetKnownIdsAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct)
    {
        IReadOnlySet<string> known = _matches.Where(m => m.Puuid == puuid && matchIds.Contains(m.MatchId)).Select(m => m.MatchId).ToHashSet();
        return Task.FromResult(known);
    }

    /// <inheritdoc />
    public Task<PlayedMatch?> FindAsync(string puuid, string matchId, CancellationToken ct)
    {
        return Task.FromResult(_matches.FirstOrDefault(m => m.Puuid == puuid && m.MatchId == matchId));
    }

    /// <inheritdoc />
    public Task AddRangeAsync(IReadOnlyList<PlayedMatch> matches, CancellationToken ct)
    {
        _matches.AddRange(matches);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedMatch>> GetAsync(string puuid, MatchQueue? queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> result = _matches
            .Where(m => m.Puuid == puuid && (queue == null || m.Queue == queue) && m.GameEndAt >= from && m.GameEndAt < to)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedMatch>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> result = _matches
            .Where(m => m.Puuid == puuid && m.Role == role && m.ChampionName == championId && m.OpponentChampionName == opponentId)
            .OrderByDescending(m => m.GameEndAt)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedMatch>> GetRecentAsync(string puuid, int count, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> result = _matches
            .Where(m => m.Puuid == puuid && !m.IsRemake && m.Role is not null && m.OpponentChampionName.Length > 0)
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedMatch>> GetLatestOfMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, int count, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> result = _matches
            .Where(m => m.Puuid == puuid && m.ChampionName == championId && m.OpponentChampionName == opponentId && m.Role == role)
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedMatch>> GetLatestAsync(string puuid, MatchQueue? queue, int count, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> result = _matches
            .Where(m => m.Puuid == puuid && (queue is null || m.Queue == queue))
            .OrderByDescending(m => m.GameEndAt)
            .Take(count)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task SetDetailsAsync(string puuid, string matchId, MatchDetails details, CancellationToken ct)
    {
        _matches.Single(m => m.Puuid == puuid && m.MatchId == matchId).Details = details;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<MatchupRecord>> GetMatchupRecordsAsync(string puuid, CancellationToken ct)
    {
        IReadOnlyList<MatchupRecord> result = LaneMatches(puuid)
            .GroupBy(m => (m.ChampionName, m.OpponentChampionName, m.Role))
            .Select(g => new MatchupRecord
            {
                ChampionId = g.Key.ChampionName,
                OpponentId = g.Key.OpponentChampionName,
                Role = g.Key.Role ?? LaneRole.Top,
                Games = g.Count(),
                Wins = g.Count(m => m.Win)
            })
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<int> CountLaneMatchesAsync(string puuid, bool withoutItemsOnly, CancellationToken ct)
    {
        return Task.FromResult(LaneMatches(puuid).Count(m => !withoutItemsOnly || m.PurchasedItems is null));
    }

    /// <inheritdoc />
    public Task<int> CountAsync(string puuid, CancellationToken ct)
    {
        return Task.FromResult(_matches.Count(m => m.Puuid == puuid && !m.IsRemake));
    }

    /// <inheritdoc />
    public Task<string?> GetMostPlayedChampionAsync(string puuid, CancellationToken ct)
    {
        string? champion = _matches
            .Where(m => m.Puuid == puuid && !m.IsRemake && m.ChampionName.Length > 0)
            .GroupBy(m => m.ChampionName)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => g.Key)
            .FirstOrDefault();
        return Task.FromResult(champion);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetIdsWithoutItemsAsync(string puuid, int count, CancellationToken ct)
    {
        IReadOnlyList<string> result = LaneMatches(puuid).Where(m => m.PurchasedItems is null).OrderByDescending(m => m.GameEndAt).Take(count).Select(m => m.MatchId).ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task SetPurchasedItemsAsync(string puuid, string matchId, IReadOnlyList<int> itemIds, CancellationToken ct)
    {
        _matches.Single(m => m.Puuid == puuid && m.MatchId == matchId).PurchasedItems = itemIds.ToList();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<PlayedMatch>> GetWithoutLaneGapAsync(string puuid, int count, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> result = LaneMatches(puuid).Where(m => !m.IsLaneGapRead).OrderByDescending(m => m.GameEndAt).Take(count).ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task SetLaneGapAsync(string puuid, string matchId, int? gap, CancellationToken ct)
    {
        PlayedMatch match = _matches.Single(m => m.Puuid == puuid && m.MatchId == matchId);
        match.IsLaneGapRead = true;
        match.CreepScoreGapAt15 = gap;
        return Task.CompletedTask;
    }

    private IEnumerable<PlayedMatch> LaneMatches(string puuid) => _matches.Where(m => m.Puuid == puuid && !m.IsRemake && m.Role is not null && m.OpponentChampionName.Length > 0);
}
