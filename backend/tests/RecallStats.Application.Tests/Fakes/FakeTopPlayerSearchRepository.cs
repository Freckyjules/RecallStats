using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Recherches demandées gardées en mémoire.</summary>
public class FakeTopPlayerSearchRepository : ITopPlayerSearchRepository
{
    private readonly List<TopPlayerSearch> _searches;

    /// <summary>Recherches enregistrées.</summary>
    public List<TopPlayerSearch> Searches
    {
        get { return _searches; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeTopPlayerSearchRepository()
    {
        _searches = new List<TopPlayerSearch>();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<TopPlayerSearch>> GetAllAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<TopPlayerSearch>>(_searches.ToList());

    /// <inheritdoc />
    public Task SaveAsync(TopPlayerSearch search, CancellationToken ct)
    {
        _searches.RemoveAll(s => s.ChampionId == search.ChampionId && s.OpponentId == search.OpponentId && s.Role == search.Role);
        _searches.Add(search);
        return Task.CompletedTask;
    }
}
