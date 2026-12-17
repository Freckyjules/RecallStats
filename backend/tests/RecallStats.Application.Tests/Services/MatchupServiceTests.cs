using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests du bilan d'un matchup de <see cref="MatchupService"/>.</summary>
public class MatchupServiceTests
{
    private readonly FakePlayedMatchRepository _matches;
    private readonly MatchupService _service;

    /// <summary>Prépare un service neuf, sans partie.</summary>
    public MatchupServiceTests()
    {
        _matches = new FakePlayedMatchRepository();
        _service = new MatchupService(new FakeRequestedPlayer(), _matches, new FakeGameDebriefRepository(), new FakeChampionCatalog(), new FakeItemCatalog());
    }

    /// <summary>Le score et l'écart de CS sont des moyennes sur les seules parties qui ont leur détail.</summary>
    [Fact]
    public async Task DescribeAsync_ShouldAverageScoreAndCreepScoreGap_OnDetailedGamesOnly()
    {
        Add(true, new MatchDetails { Kills = 8, Deaths = 2, Assists = 6, CreepScore = 210, Opponent = new OpponentDetails { CreepScore = 200 } });
        Add(false, new MatchDetails { Kills = 4, Deaths = 6, Assists = 2, CreepScore = 180 });
        Add(true, null);

        MatchupDto matchup = await _service.DescribeAsync("puuid", "Ahri", "Zed", LaneRole.Mid, CancellationToken.None);

        Assert.Equal((3, 2), (matchup.Games, matchup.Wins));
        Assert.Equal((6.0, 4.0, 4.0), (matchup.AverageKills, matchup.AverageDeaths, matchup.AverageAssists));
        Assert.Equal(10.0, matchup.AverageCreepScoreGap);
    }

    /// <summary>Sans aucun détail, le score et l'écart restent inconnus.</summary>
    [Fact]
    public async Task DescribeAsync_ShouldLeaveAveragesEmpty_WhenNoDetail()
    {
        Add(true, null);

        MatchupDto matchup = await _service.DescribeAsync("puuid", "Ahri", "Zed", LaneRole.Mid, CancellationToken.None);

        Assert.Null(matchup.AverageKills);
        Assert.Null(matchup.AverageCreepScoreGap);
    }

    private void Add(bool win, MatchDetails? details)
    {
        _matches.Matches.Add(new PlayedMatch
        {
            MatchId = $"EUW1_{_matches.Matches.Count + 1}",
            Puuid = "puuid",
            Role = LaneRole.Mid,
            Win = win,
            ChampionName = "Ahri",
            OpponentChampionName = "Zed",
            GameEndAt = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero).AddHours(_matches.Matches.Count),
            Details = details
        });
    }
}
