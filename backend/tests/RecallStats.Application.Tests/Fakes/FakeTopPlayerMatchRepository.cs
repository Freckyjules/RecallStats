using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Parties des meilleurs joueurs gardées en mémoire.</summary>
public class FakeTopPlayerMatchRepository : ITopPlayerMatchRepository
{
    private readonly List<TopPlayerMatch> _matches;

    /// <summary>Parties enregistrées.</summary>
    public List<TopPlayerMatch> Matches
    {
        get { return _matches; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeTopPlayerMatchRepository()
    {
        _matches = new List<TopPlayerMatch>();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TopPlayerMatch>> GetReadAsync(string puuid, CancellationToken ct)
    {
        IReadOnlyList<TopPlayerMatch> read = _matches.Where(m => m.Puuid == puuid).ToList();
        return Task.FromResult(read);
    }

    /// <inheritdoc />
    public Task AddAsync(TopPlayerMatch match, CancellationToken ct)
    {
        match.Id = _matches.Count + 1;
        _matches.Add(match);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TopPlayerMatch>> GetMatchupAsync(string championId, string opponentId, LaneRole role, IReadOnlyList<string> patches, CancellationToken ct)
    {
        IReadOnlyList<TopPlayerMatch> found = _matches
            .Where(m => m.ChampionName == championId && m.OpponentChampionName == opponentId && m.Role == role && !m.IsRemake && patches.Contains(m.Patch))
            .ToList();
        return Task.FromResult(found);
    }

    /// <inheritdoc />
    public Task SetPurchasedItemsAsync(int id, IReadOnlyList<int> itemIds, CancellationToken ct)
    {
        _matches.Single(m => m.Id == id).PurchasedItems = itemIds.ToList();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteOtherPatchesAsync(IReadOnlyList<string> patches, CancellationToken ct)
    {
        _matches.RemoveAll(m => !patches.Contains(m.Patch));
        return Task.CompletedTask;
    }
}
