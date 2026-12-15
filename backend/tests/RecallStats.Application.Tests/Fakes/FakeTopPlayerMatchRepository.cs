using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Parties des meilleurs joueurs gardées en mémoire.</summary>
public class FakeTopPlayerMatchRepository : ITopPlayerMatchRepository
{
    private readonly List<TopPlayerMatch> _matches;
    private readonly List<SweptMatch> _swept;

    /// <summary>Parties enregistrées.</summary>
    public List<TopPlayerMatch> Matches
    {
        get { return _matches; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeTopPlayerMatchRepository()
    {
        _matches = new List<TopPlayerMatch>();
        _swept = new List<SweptMatch>();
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
    public Task MarkSpecialistGamesAsync(string puuid, CancellationToken ct)
    {
        foreach (TopPlayerMatch match in _matches.Where(m => m.Puuid == puuid))
        {
            match.IsSpecialistGame = true;
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetUnsweptAsync(IReadOnlyList<string> matchIds, CancellationToken ct)
    {
        IReadOnlyList<string> unswept = matchIds.Where(id => !_swept.Exists(m => m.MatchId == id)).ToList();
        return Task.FromResult(unswept);
    }

    /// <inheritdoc />
    public Task AddSweptAsync(SweptMatch match, IReadOnlyList<TopPlayerMatch> games, CancellationToken ct)
    {
        foreach (TopPlayerMatch game in games)
        {
            TopPlayerMatch? existing = _matches.Find(m => m.MatchId == game.MatchId && m.Puuid == game.Puuid);
            if (existing is not null)
            {
                existing.IsMasterGame = true;
            }
            else
            {
                game.Id = _matches.Count + 1;
                _matches.Add(game);
            }
        }

        _swept.Add(match);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteOtherPatchesAsync(IReadOnlyList<string> patches, CancellationToken ct)
    {
        _matches.RemoveAll(m => !patches.Contains(m.Patch));
        _swept.RemoveAll(m => !patches.Contains(m.Patch));
        return Task.CompletedTask;
    }
}
