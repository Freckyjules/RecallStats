using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Meilleurs joueurs gardés en mémoire.</summary>
public class FakeTopPlayerRepository : ITopPlayerRepository
{
    private readonly List<TopPlayer> _players;

    /// <summary>Joueurs enregistrés.</summary>
    public List<TopPlayer> Players
    {
        get { return _players; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeTopPlayerRepository()
    {
        _players = new List<TopPlayer>();
    }

    /// <inheritdoc />
    public Task<DateTimeOffset?> GetLastListedAtAsync(string region, CancellationToken ct) => Task.FromResult(_players.Find(p => p.Region == region)?.ListedAt);

    /// <inheritdoc />
    public Task ReplaceAsync(string region, IReadOnlyList<TopPlayer> players, CancellationToken ct)
    {
        _players.RemoveAll(p => p.Region == region);
        _players.AddRange(players);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TopPlayer>> GetToSurveyAsync(string region, DateTimeOffset surveyedBefore, int count, CancellationToken ct)
    {
        IReadOnlyList<TopPlayer> players = _players.Where(p => p.Region == region && (p.SurveyedAt is null || p.SurveyedAt < surveyedBefore)).Take(count).ToList();
        return Task.FromResult(players);
    }

    /// <inheritdoc />
    public Task UpdateAsync(IReadOnlyList<TopPlayer> players, CancellationToken ct) => Task.CompletedTask;

    /// <inheritdoc />
    public Task<IReadOnlyList<TopPlayer>> GetSpecialistsAsync(string region, int championKey, CancellationToken ct)
    {
        IReadOnlyList<TopPlayer> specialists = _players.Where(p => p.Region == region && p.SpecialtyKeys.Contains(championKey)).ToList();
        return Task.FromResult(specialists);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetMasterPuuidsAsync(string region, CancellationToken ct)
    {
        IReadOnlyList<string> puuids = _players.Where(p => p.Region == region && p.IsMaster).Select(p => p.Puuid).ToList();
        return Task.FromResult(puuids);
    }

    /// <inheritdoc />
    public Task<TopPlayer?> GetNextToReadAsync(string region, DateTimeOffset readBefore, CancellationToken ct)
    {
        TopPlayer? player = _players
            .Where(p => p.Region == region && p.IsMaster && (p.MatchesReadAt is null || p.MatchesReadAt < readBefore))
            .OrderBy(p => p.MatchesReadAt ?? DateTimeOffset.MinValue)
            .FirstOrDefault();
        return Task.FromResult(player);
    }

    /// <inheritdoc />
    public Task SetMatchesReadAsync(int id, DateTimeOffset readAt, CancellationToken ct)
    {
        _players.Single(p => p.Id == id).MatchesReadAt = readAt;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<int> CountMastersAsync(bool readOnly, CancellationToken ct) => Task.FromResult(_players.Count(p => p.IsMaster && (!readOnly || p.MatchesReadAt is not null)));

    /// <inheritdoc />
    public Task<int> CountAsync(bool neverSurveyedOnly, CancellationToken ct) => Task.FromResult(_players.Count(p => !neverSurveyedOnly || p.SurveyedAt is null));
}
