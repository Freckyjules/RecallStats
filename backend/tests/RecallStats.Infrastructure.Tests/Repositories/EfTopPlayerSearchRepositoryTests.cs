using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.Repositories;

namespace RecallStats.Infrastructure.Tests.Repositories;

/// <summary>Tests du stockage des recherches demandées, sur une vraie base SQLite en mémoire.</summary>
public class EfTopPlayerSearchRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset _now = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection;
    private readonly RecallStatsDbContext _context;
    private readonly EfTopPlayerSearchRepository _repository;

    /// <summary>Prépare une base vide, au dernier schéma.</summary>
    public EfTopPlayerSearchRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _context = new RecallStatsDbContext(new DbContextOptionsBuilder<RecallStatsDbContext>().UseSqlite(_connection).Options);
        _context.Database.Migrate();
        _repository = new EfTopPlayerSearchRepository(_context);
    }

    /// <summary>Redemander un matchup met à jour sa date au lieu de l'ajouter une seconde fois.</summary>
    [Fact]
    public async Task SaveAsync_ShouldUpdateDate_WhenMatchupIsAlreadySaved()
    {
        await _repository.SaveAsync(Search(LaneRole.Mid, _now), CancellationToken.None);
        await _repository.SaveAsync(Search(LaneRole.Top, _now), CancellationToken.None);

        await _repository.SaveAsync(Search(LaneRole.Mid, _now.AddDays(2)), CancellationToken.None);

        IReadOnlyList<TopPlayerSearch> searches = await _repository.GetAllAsync(CancellationToken.None);
        Assert.Equal(new[] { (LaneRole.Mid, _now.AddDays(2)), (LaneRole.Top, _now) }, searches.OrderBy(s => s.Id).Select(s => (s.Role, s.RequestedAt)));
    }

    /// <summary>Ferme la base du test.</summary>
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    private static TopPlayerSearch Search(LaneRole role, DateTimeOffset requestedAt)
    {
        return new TopPlayerSearch { ChampionId = "Mordekaiser", ChampionKey = 82, OpponentId = "Darius", Role = role, RequestedAt = requestedAt };
    }
}
