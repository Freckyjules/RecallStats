using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.Repositories;

namespace RecallStats.Infrastructure.Tests.Repositories;

/// <summary>Tests du stockage des meilleurs joueurs, sur une vraie base SQLite en mémoire.</summary>
public class EfTopPlayerRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset _now = new DateTimeOffset(2026, 12, 13, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection;
    private readonly RecallStatsDbContext _context;
    private readonly EfTopPlayerRepository _repository;

    /// <summary>Prépare une base vide, au dernier schéma.</summary>
    public EfTopPlayerRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _context = new RecallStatsDbContext(new DbContextOptionsBuilder<RecallStatsDbContext>().UseSqlite(_connection).Options);
        _context.Database.Migrate();
        _repository = new EfTopPlayerRepository(_context);
    }

    /// <summary>Un nouveau classement garde les champions connus, ajoute les nouveaux joueurs et retire ceux descendus trop bas.</summary>
    [Fact]
    public async Task ReplaceAsync_ShouldKeepSpecialties_AndRemovePlayersWhoLeft()
    {
        await _repository.ReplaceAsync("KR", new List<TopPlayer> { Player("reste", 100, 82), Player("part", 50, 82) }, CancellationToken.None);

        await _repository.ReplaceAsync("KR", new List<TopPlayer> { Player("reste", 300), Player("nouveau", 10) }, CancellationToken.None);

        TopPlayer specialist = Assert.Single(await _repository.GetSpecialistsAsync("KR", 82, CancellationToken.None));
        Assert.Equal(("reste", 300), (specialist.Puuid, specialist.LeaguePoints));
        Assert.Equal(2, await _repository.CountAsync(false, CancellationToken.None));
        Assert.Equal(_now, await _repository.GetLastListedAtAsync("KR", CancellationToken.None));
        Assert.Null(await _repository.GetLastListedAtAsync("EUW", CancellationToken.None));
    }

    /// <summary>Celui dont c'est le champion principal passe devant un joueur mieux classé dont ce n'est que le deuxième.</summary>
    [Fact]
    public async Task GetSpecialistsAsync_ShouldPutMainsFirst()
    {
        await _repository.ReplaceAsync("KR", new List<TopPlayer> { Player("second", 900, 1, 82), Player("principal", 10, 82, 1), Player("autre", 999, 820) }, CancellationToken.None);

        IReadOnlyList<TopPlayer> specialists = await _repository.GetSpecialistsAsync("KR", 82, CancellationToken.None);

        Assert.Equal(new[] { "principal", "second" }, specialists.Select(p => p.Puuid));
    }

    /// <summary>Les joueurs jamais lus passent d'abord, par LP, puis ceux dont la lecture est trop vieille.</summary>
    [Fact]
    public async Task GetToSurveyAsync_ShouldPutUnknownPlayersFirst()
    {
        TopPlayer old = Player("ancien", 999);
        old.SurveyedAt = _now.AddDays(-20);
        TopPlayer recent = Player("recent", 999);
        recent.SurveyedAt = _now.AddDays(-1);
        await _repository.ReplaceAsync("KR", new List<TopPlayer> { old, recent, Player("petit", 1), Player("grand", 500) }, CancellationToken.None);

        IReadOnlyList<TopPlayer> players = await _repository.GetToSurveyAsync("KR", _now.AddDays(-14), 10, CancellationToken.None);

        Assert.Equal(new[] { "grand", "petit", "ancien" }, players.Select(p => p.Puuid));
    }

    /// <summary>La lecture « Master + » prend d'abord les Master jamais lus, par LP, puis ceux lus il y a trop longtemps, et ignore le Diamant I et les joueurs lus récemment.</summary>
    [Fact]
    public async Task GetNextToReadAsync_ShouldPutNeverReadMastersFirst()
    {
        TopPlayer old = Player("ancien", 999);
        TopPlayer recent = Player("recent", 500);
        TopPlayer fresh = Player("nouveau", 10);
        TopPlayer diamond = Player("diamant", 100);
        foreach (TopPlayer player in new[] { old, recent, fresh })
        {
            player.IsMaster = true;
        }

        await _repository.ReplaceAsync("KR", new List<TopPlayer> { old, recent, fresh, diamond }, CancellationToken.None);
        TopPlayer first = (await _repository.GetNextToReadAsync("KR", _now, CancellationToken.None))!;
        await _repository.SetMatchesReadAsync(first.Id, _now.AddDays(-2), CancellationToken.None);
        TopPlayer second = (await _repository.GetNextToReadAsync("KR", _now.AddDays(-1), CancellationToken.None))!;
        await _repository.SetMatchesReadAsync(second.Id, _now, CancellationToken.None);
        TopPlayer third = (await _repository.GetNextToReadAsync("KR", _now.AddDays(-1), CancellationToken.None))!;
        await _repository.SetMatchesReadAsync(third.Id, _now, CancellationToken.None);

        TopPlayer? next = await _repository.GetNextToReadAsync("KR", _now.AddDays(-1), CancellationToken.None);

        Assert.Equal(new[] { "ancien", "recent", "nouveau", "ancien" }, new[] { first.Puuid, second.Puuid, third.Puuid, next?.Puuid });
        Assert.Equal((3, 3), (await _repository.CountMastersAsync(false, CancellationToken.None), await _repository.CountMastersAsync(true, CancellationToken.None)));
        Assert.Equal(new[] { "ancien", "nouveau", "recent" }, (await _repository.GetMasterPuuidsAsync("KR", CancellationToken.None)).Order());
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }

    private static TopPlayer Player(string puuid, int leaguePoints, params int[] championKeys)
    {
        return new TopPlayer { Puuid = puuid, Region = "KR", LeaguePoints = leaguePoints, ListedAt = _now, SpecialtyKeys = championKeys.ToList() };
    }
}
