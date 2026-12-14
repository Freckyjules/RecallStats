using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la liste des parties de <see cref="GameListService"/>.</summary>
public class GameListServiceTests
{
    private static readonly DateTimeOffset _now = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

    private readonly FakePlayedMatchRepository _matches;
    private readonly FakeRiotStatsClient _riot;
    private readonly GameListService _service;

    /// <summary>Prépare un service neuf : un compte est suivi, sans partie.</summary>
    public GameListServiceTests()
    {
        FakeRequestedPlayer player = new FakeRequestedPlayer();
        player.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _matches = new FakePlayedMatchRepository();
        _riot = new FakeRiotStatsClient();
        _service = new GameListService(player, _matches, new FakeRankSnapshotRepository(), _riot, new FakeChampionCatalog(), new FakeItemCatalog(), new FakeLoadoutCatalog());
    }

    /// <summary>Le détail déjà gardé n'est pas redemandé à Riot.</summary>
    [Fact]
    public async Task GetAsync_ShouldNotCallRiot_WhenDetailsAreKnown()
    {
        AddGames(3, true);

        GameListDto list = await GetAsync(10);

        Assert.Equal(0, _riot.MatchReadCount);
        Assert.False(list.HasMissingDetails);
    }

    /// <summary>Une demande ne lit jamais plus de 10 parties chez Riot, et garde ce qu'elle a lu.</summary>
    [Fact]
    public async Task GetAsync_ShouldReadTenDetailsAtMost()
    {
        AddGames(15, false);

        GameListDto first = await GetAsync(15);
        int firstReads = _riot.MatchReadCount;
        GameListDto second = await GetAsync(15);

        Assert.Equal((10, true), (firstReads, first.HasMissingDetails));
        Assert.Equal((15, false), (_riot.MatchReadCount, second.HasMissingDetails));
    }

    /// <summary>Un objet que Data Dragon ne connaît pas est ignoré, sans casser la liste.</summary>
    [Fact]
    public async Task GetAsync_ShouldIgnoreUnknownItems()
    {
        AddGames(1, true);
        _matches.Matches[0].Details = new MatchDetails { ItemIds = new List<int> { 999_999, 3118 }, KeystoneId = 1, SummonerSpellIds = new List<int> { 4, 999 } };

        GameListDto list = await GetAsync(10);

        GameDetailsDto details = Assert.IsType<GameDetailsDto>(list.Games[0].Details);
        Assert.Equal(3118, Assert.Single(details.Items).Id);
        Assert.Null(details.Keystone);
        Assert.Equal("Saut éclair", Assert.Single(details.SummonerSpells).Name);
    }

    private void AddGames(int count, bool withDetails)
    {
        for (int i = 0; i < count; i++)
        {
            DateTimeOffset end = _now.AddHours(-i);
            _matches.Matches.Add(new PlayedMatch { MatchId = $"{i}", Puuid = "puuid", Queue = MatchQueue.Normal, GameEndAt = end, ChampionName = "Ahri", Details = withDetails ? new MatchDetails() : null });
            _riot.Matches.Add(new RiotMatchDto { MatchId = $"{i}", Queue = MatchQueue.Normal, GameEndAt = end, ChampionName = "Ahri", Details = new MatchDetails() });
        }
    }

    private async Task<GameListDto> GetAsync(int count)
    {
        Result<GameListDto> result = await _service.GetAsync(new GameListQueryDto { Count = count }, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
