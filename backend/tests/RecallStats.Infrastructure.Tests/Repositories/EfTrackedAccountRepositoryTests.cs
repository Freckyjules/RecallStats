using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.Repositories;

namespace RecallStats.Infrastructure.Tests.Repositories;

/// <summary>Tests du stockage des joueurs suivis, sur une vraie base SQLite en mémoire.</summary>
public class EfTrackedAccountRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly RecallStatsDbContext _context;
    private readonly EfTrackedAccountRepository _repository;

    /// <summary>Prépare une base vide, au dernier schéma.</summary>
    public EfTrackedAccountRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _context = new RecallStatsDbContext(new DbContextOptionsBuilder<RecallStatsDbContext>().UseSqlite(_connection).Options);
        _context.Database.Migrate();
        _repository = new EfTrackedAccountRepository(_context);
    }

    /// <summary>Afficher un autre compte garde le précédent parmi les joueurs suivis.</summary>
    [Fact]
    public async Task SetCurrentAsync_ShouldKeepPreviousPlayerTracked()
    {
        await _repository.SetCurrentAsync(Account("zephyr"), CancellationToken.None);

        await _repository.SetCurrentAsync(Account("nova"), CancellationToken.None);

        Assert.Equal("nova", (await _repository.GetAsync(CancellationToken.None))?.Puuid);
        Assert.Equal(2, (await _repository.GetAllAsync(CancellationToken.None)).Count);
    }

    /// <summary>L'historique suit le nouvel identifiant ; une partie en double n'est gardée qu'une fois, les notes le sont toutes.</summary>
    [Fact]
    public async Task ChangePuuidAsync_ShouldMoveHistory_WithoutLosingNotes()
    {
        await _repository.SetCurrentAsync(Account("ancien"), CancellationToken.None);
        _context.PlayedMatches.AddRange(Match("ancien", "EUW1_1"), Match("ancien", "EUW1_2"), Match("nouveau", "EUW1_2"));
        _context.MatchupNotes.AddRange(Note("ancien", "EUW1_2", "avant"), Note("nouveau", "EUW1_2", "après"));
        _context.RankSnapshots.Add(new RankSnapshot { Puuid = "ancien", Queue = RankedQueue.SoloDuo, Tier = "GOLD", Division = "II" });
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        await _repository.ChangePuuidAsync("ancien", "nouveau", CancellationToken.None);

        Assert.Equal("nouveau", (await _repository.GetAsync(CancellationToken.None))?.Puuid);
        Assert.Equal(2, await _context.PlayedMatches.CountAsync(m => m.Puuid == "nouveau"));
        Assert.Equal(2, await _context.MatchupNotes.CountAsync(n => n.Puuid == "nouveau"));
        Assert.Equal(1, await _context.RankSnapshots.CountAsync(s => s.Puuid == "nouveau"));
        Assert.False(await _context.PlayedMatches.AnyAsync(m => m.Puuid == "ancien"));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }

    private static TrackedAccount Account(string puuid) => new TrackedAccount { Puuid = puuid, GameName = puuid, TagLine = "EUW", Region = "EUW" };

    private static PlayedMatch Match(string puuid, string matchId)
    {
        return new PlayedMatch { Puuid = puuid, MatchId = matchId, Queue = MatchQueue.SoloDuo, Role = LaneRole.Mid, ChampionName = "Ahri", OpponentChampionName = "Zed" };
    }

    private static MatchupNote Note(string puuid, string matchId, string text)
    {
        return new MatchupNote { Puuid = puuid, MatchId = matchId, ChampionId = "Ahri", OpponentId = "Zed", Role = LaneRole.Mid, Text = text };
    }
}
