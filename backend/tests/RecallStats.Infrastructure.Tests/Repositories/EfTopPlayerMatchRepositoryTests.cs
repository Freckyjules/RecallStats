using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.Repositories;

namespace RecallStats.Infrastructure.Tests.Repositories;

/// <summary>Tests du stockage des parties des meilleurs joueurs, sur une vraie base SQLite en mémoire.</summary>
public class EfTopPlayerMatchRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly RecallStatsDbContext _context;
    private readonly EfTopPlayerMatchRepository _repository;

    /// <summary>Prépare une base vide, au dernier schéma.</summary>
    public EfTopPlayerMatchRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _context = new RecallStatsDbContext(new DbContextOptionsBuilder<RecallStatsDbContext>().UseSqlite(_connection).Options);
        _context.Database.Migrate();
        _repository = new EfTopPlayerMatchRepository(_context);
    }

    /// <summary>Une partie lue pour « Master + » ajoute les joueurs inconnus, note ceux déjà lus par un spécialiste, et n'est plus à lire.</summary>
    [Fact]
    public async Task AddSweptAsync_ShouldAddNewGames_AndMarkKnownOnes()
    {
        await _repository.AddAsync(Game("EUW1_1", "a", true, false), CancellationToken.None);

        await _repository.AddSweptAsync(
            new SweptMatch { MatchId = "EUW1_1", Region = "EUW", Patch = "16.24" },
            new List<TopPlayerMatch> { Game("EUW1_1", "a", false, true), Game("EUW1_1", "b", false, true) },
            CancellationToken.None);

        List<TopPlayerMatch> games = await _context.TopPlayerMatches.AsNoTracking().OrderBy(m => m.Puuid).ToListAsync();
        Assert.Equal(new[] { ("a", true, true), ("b", false, true) }, games.Select(m => (m.Puuid, m.IsSpecialistGame, m.IsMasterGame)));
        Assert.Equal(new[] { "EUW1_2" }, await _repository.GetUnsweptAsync(new List<string> { "EUW1_1", "EUW1_2" }, CancellationToken.None));
    }

    /// <summary>Les parties déjà lues pour « Master + » d'un joueur deviennent des parties de spécialiste quand il en est un.</summary>
    [Fact]
    public async Task MarkSpecialistGamesAsync_ShouldMarkOnlyThePlayerGames()
    {
        await _repository.AddAsync(Game("EUW1_1", "a", false, true), CancellationToken.None);
        await _repository.AddAsync(Game("EUW1_1", "b", false, true), CancellationToken.None);

        await _repository.MarkSpecialistGamesAsync("a", CancellationToken.None);

        List<TopPlayerMatch> games = await _context.TopPlayerMatches.AsNoTracking().OrderBy(m => m.Puuid).ToListAsync();
        Assert.Equal(new[] { true, false }, games.Select(m => m.IsSpecialistGame));
    }

    /// <summary>Un nouveau patch fait oublier les parties lues des patchs trop anciens.</summary>
    [Fact]
    public async Task DeleteOtherPatchesAsync_ShouldForgetOldSweptMatches()
    {
        await _repository.AddSweptAsync(new SweptMatch { MatchId = "EUW1_1", Region = "EUW", Patch = "16.21" }, new List<TopPlayerMatch>(), CancellationToken.None);

        await _repository.DeleteOtherPatchesAsync(new List<string> { "16.24" }, CancellationToken.None);

        Assert.Equal(new[] { "EUW1_1" }, await _repository.GetUnsweptAsync(new List<string> { "EUW1_1" }, CancellationToken.None));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }

    private static TopPlayerMatch Game(string matchId, string puuid, bool isSpecialistGame, bool isMasterGame)
    {
        return new TopPlayerMatch
        {
            MatchId = matchId,
            Puuid = puuid,
            Region = "EUW",
            Patch = "16.24",
            ChampionName = "Ahri",
            OpponentChampionName = "Zed",
            IsSpecialistGame = isSpecialistGame,
            IsMasterGame = isMasterGame
        };
    }
}
