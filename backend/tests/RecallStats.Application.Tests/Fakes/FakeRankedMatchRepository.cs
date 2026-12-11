using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Parties classées déjà lues, en mémoire.</summary>
public class FakeRankedMatchRepository : IRankedMatchRepository
{
    private readonly List<RankedMatch> _matches;

    /// <summary>Toutes les parties stockées.</summary>
    public List<RankedMatch> Matches
    {
        get { return _matches; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeRankedMatchRepository()
    {
        _matches = new List<RankedMatch>();
    }

    /// <inheritdoc />
    public Task<IReadOnlySet<string>> GetKnownIdsAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct)
    {
        IReadOnlySet<string> known = _matches.Where(m => m.Puuid == puuid && matchIds.Contains(m.MatchId)).Select(m => m.MatchId).ToHashSet();
        return Task.FromResult(known);
    }

    /// <inheritdoc />
    public Task<RankedMatch?> FindAsync(string puuid, string matchId, CancellationToken ct)
    {
        return Task.FromResult(_matches.FirstOrDefault(m => m.Puuid == puuid && m.MatchId == matchId));
    }

    /// <inheritdoc />
    public Task AddRangeAsync(IReadOnlyList<RankedMatch> matches, CancellationToken ct)
    {
        _matches.AddRange(matches);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RankedMatch>> GetAsync(string puuid, RankedQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        IReadOnlyList<RankedMatch> result = _matches
            .Where(m => m.Puuid == puuid && m.Queue == queue && m.GameEndAt >= from && m.GameEndAt < to)
            .ToList();
        return Task.FromResult(result);
    }
}
