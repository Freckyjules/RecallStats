using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests des statistiques par champion de <see cref="ChampionStatsService"/>.</summary>
public class ChampionStatsServiceTests
{
    private readonly FakeRequestedPlayer _accounts;
    private readonly FakePlayedMatchRepository _matches;
    private readonly ChampionStatsService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi, saison commencée le 08/01/2026.</summary>
    public ChampionStatsServiceTests()
    {
        _accounts = new FakeRequestedPlayer();
        _accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _matches = new FakePlayedMatchRepository();
        FakeTimeProvider time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new ChampionStatsService(_accounts, _matches, new FakeChampionCatalog(), Options.Create(new SeasonOptions { Start = new DateOnly(2026, 1, 8) }), time);
    }

    /// <summary>Le plus joué passe devant ; à égalité, le meilleur pourcentage, puis l'ordre alphabétique du nom affiché.</summary>
    [Fact]
    public async Task GetAsync_ShouldSortByGamesThenWinRateThenName()
    {
        Add("Zed", true);
        Add("Zed", false);
        Add("Zed", false);
        Add("LeeSin", true);
        Add("LeeSin", false);
        Add("Ahri", true);
        Add("Ahri", false);
        Add("Lux", true);
        Add("Lux", true);

        ChampionStatsDto stats = await GetValueAsync(new ChampionStatsQueryDto());

        Assert.Equal(new[] { "Zed", "Lux", "Ahri", "Lee Sin" }, stats.Champions.Select(c => c.Champion.Name));
        ChampionStatsRowDto zed = stats.Champions[0];
        Assert.Equal((3, 1, 2, 33.3), (zed.Games, zed.Wins, zed.Losses, zed.WinRate));
    }

    /// <summary>Seules les parties du type et de la période choisis comptent, sans les remakes.</summary>
    [Fact]
    public async Task GetAsync_ShouldIgnoreRemakesOtherQueuesAndOldGames()
    {
        Add("Ahri", true);
        Add("Ahri", true, isRemake: true);
        Add("Ahri", true, queue: MatchQueue.Flex);
        Add("Ahri", true, daysAgo: 400);

        ChampionStatsDto stats = await GetValueAsync(new ChampionStatsQueryDto { Queue = MatchQueue.SoloDuo });

        Assert.Equal(1, Assert.Single(stats.Champions).Games);
    }

    /// <summary>Un même champion écrit avec une autre casse par Riot reste une seule ligne.</summary>
    [Fact]
    public async Task GetAsync_ShouldGroupChampionNamesIgnoringCase()
    {
        Add("FiddleSticks", true);
        Add("Fiddlesticks", false);

        ChampionStatsDto stats = await GetValueAsync(new ChampionStatsQueryDto());

        Assert.Equal(2, Assert.Single(stats.Champions).Games);
    }

    /// <summary>Sans compte suivi, l'erreur dédiée est renvoyée.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenNoAccountIsTracked()
    {
        _accounts.Account = null;

        Result<ChampionStatsDto> result = await _service.GetAsync(new ChampionStatsQueryDto(), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    private static ChampionStatsRowDto Row(ChampionStatsDto stats, string name) => stats.Champions.Single(c => c.Champion.Name == name);

    private void Add(string champion, bool win, int daysAgo = 1, MatchQueue queue = MatchQueue.SoloDuo, bool isRemake = false)
    {
        _matches.Matches.Add(new PlayedMatch
        {
            MatchId = $"EUW1_{_matches.Matches.Count}",
            Puuid = "puuid",
            Queue = queue,
            ChampionName = champion,
            Win = win,
            IsRemake = isRemake,
            GameEndAt = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero).AddDays(-daysAgo)
        });
    }

    private async Task<ChampionStatsDto> GetValueAsync(ChampionStatsQueryDto query)
    {
        Result<ChampionStatsDto> result = await _service.GetAsync(query, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
