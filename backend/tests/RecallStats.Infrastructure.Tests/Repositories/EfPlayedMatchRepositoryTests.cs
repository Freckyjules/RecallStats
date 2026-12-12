using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.Repositories;

namespace RecallStats.Infrastructure.Tests.Repositories;

/// <summary>Tests du stockage des objets achetés, sur une vraie base SQLite en mémoire.</summary>
public class EfPlayedMatchRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly RecallStatsDbContext _context;
    private readonly EfPlayedMatchRepository _repository;

    /// <summary>Prépare une base vide, au dernier schéma.</summary>
    public EfPlayedMatchRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _context = new RecallStatsDbContext(new DbContextOptionsBuilder<RecallStatsDbContext>().UseSqlite(_connection).Options);
        _context.Database.Migrate();
        _repository = new EfPlayedMatchRepository(_context);
    }

    /// <summary>Une partie sans aucun achat est bien lue : elle ne doit pas être redemandée à Riot.</summary>
    [Fact]
    public async Task SetPurchasedItemsAsync_ShouldKeepOrder_AndMarkMatchAsRead()
    {
        await _repository.AddRangeAsync(new List<PlayedMatch> { Match("ancienne", 1), Match("recente", 2), Match("vide", 3) }, CancellationToken.None);

        await _repository.SetPurchasedItemsAsync("puuid", "recente", new List<int> { 4645, 3118 }, CancellationToken.None);
        await _repository.SetPurchasedItemsAsync("puuid", "vide", new List<int>(), CancellationToken.None);

        Assert.Equal(new List<int> { 4645, 3118 }, (await _repository.FindAsync("puuid", "recente", CancellationToken.None))?.PurchasedItems);
        Assert.Equal("ancienne", Assert.Single(await _repository.GetIdsWithoutItemsAsync("puuid", 10, CancellationToken.None)));
        Assert.Equal(3, await _repository.CountLaneMatchesAsync("puuid", false, CancellationToken.None));
        Assert.Equal(1, await _repository.CountLaneMatchesAsync("puuid", true, CancellationToken.None));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }

    private static PlayedMatch Match(string id, int day)
    {
        return new PlayedMatch
        {
            MatchId = id,
            Puuid = "puuid",
            Role = LaneRole.Mid,
            ChampionName = "Ahri",
            OpponentChampionName = "Zed",
            GameEndAt = new DateTimeOffset(2026, 12, day, 0, 0, 0, TimeSpan.Zero)
        };
    }
}
