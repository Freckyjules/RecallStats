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

    /// <summary>Avec un matchup demandé, seules ses parties sont listées, toutes files confondues.</summary>
    [Fact]
    public async Task GetAsync_ShouldListOnlyTheMatchup_WhenOneIsRequested()
    {
        AddGame("1", "Ahri", "Zed", LaneRole.Mid, MatchQueue.SoloDuo);
        AddGame("2", "Ahri", "Zed", LaneRole.Mid, MatchQueue.Normal);
        AddGame("3", "Ahri", "Garen", LaneRole.Mid, MatchQueue.Normal);
        AddGame("4", "Ahri", "Zed", LaneRole.Top, MatchQueue.Normal);
        AddGame("5", "Lux", "Zed", LaneRole.Mid, MatchQueue.Normal);

        GameListDto list = await GetAsync(new GameListQueryDto { Count = 5, ChampionId = "Ahri", OpponentId = "Zed", Role = LaneRole.Mid });

        Assert.Equal(new[] { "1", "2" }, list.Games.Select(g => g.MatchId));
    }

    /// <summary>Une partie gardée sans les chiffres de l'adversaire est relue chez Riot pour les avoir.</summary>
    [Fact]
    public async Task GetAsync_ShouldReadAgain_WhenOpponentDetailsAreMissing()
    {
        AddGame("1", "Ahri", "Zed", LaneRole.Mid, MatchQueue.Normal);
        _riot.Matches[0].Details = new MatchDetails { Opponent = new OpponentDetails { Kills = 9, ItemIds = new List<int> { 3118 } } };

        GameListDto list = await GetAsync(new GameListQueryDto());

        GameOpponentDto opponent = Assert.IsType<GameOpponentDto>(list.Games[0].Details?.Opponent);
        Assert.Equal((1, 9, 3118), (_riot.MatchReadCount, opponent.Kills, Assert.Single(opponent.Items).Id));
        Assert.False(list.HasMissingDetails);
    }

    /// <summary>Sans adversaire de lane connu, il n'y a rien à relire.</summary>
    [Fact]
    public async Task GetAsync_ShouldNotReadAgain_WhenThereIsNoLaneOpponent()
    {
        AddGame("1", "Ahri", string.Empty, null, MatchQueue.Normal);

        GameListDto list = await GetAsync(new GameListQueryDto());

        Assert.Equal(0, _riot.MatchReadCount);
        Assert.False(list.HasMissingDetails);
    }

    private void AddGame(string matchId, string champion, string opponent, LaneRole? role, MatchQueue queue)
    {
        DateTimeOffset end = _now.AddHours(-int.Parse(matchId));
        _matches.Matches.Add(new PlayedMatch { MatchId = matchId, Puuid = "puuid", Queue = queue, GameEndAt = end, ChampionName = champion, OpponentChampionName = opponent, Role = role, Details = new MatchDetails() });
        _riot.Matches.Add(new RiotMatchDto { MatchId = matchId, Queue = queue, GameEndAt = end, ChampionName = champion, OpponentChampionName = opponent, Role = role, Details = new MatchDetails() });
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

    private async Task<GameListDto> GetAsync(int count) => await GetAsync(new GameListQueryDto { Count = count });

    private async Task<GameListDto> GetAsync(GameListQueryDto query)
    {
        Result<GameListDto> result = await _service.GetAsync(query, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
