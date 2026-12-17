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

    /// <summary>Le score se moyenne sur les parties qui ont leur détail, l'écart de CS sur celles relues à 15 min.</summary>
    [Fact]
    public async Task DescribeAsync_ShouldAverageScore_AndCreepScoreGapAtFifteen()
    {
        Add(true, new MatchDetails { Kills = 8, Deaths = 2, Assists = 6 }, 10);
        Add(false, new MatchDetails { Kills = 4, Deaths = 6, Assists = 2 }, null);
        Add(true, null, 20);

        MatchupDto matchup = await _service.DescribeAsync("puuid", "Ahri", "Zed", LaneRole.Mid, CancellationToken.None);

        Assert.Equal((3, 2), (matchup.Games, matchup.Wins));
        Assert.Equal((6.0, 4.0, 4.0), (matchup.AverageKills, matchup.AverageDeaths, matchup.AverageAssists));
        Assert.Equal(15.0, matchup.AverageCreepScoreGapAt15);
    }

    /// <summary>Sans aucun détail, le score et l'écart restent inconnus.</summary>
    [Fact]
    public async Task DescribeAsync_ShouldLeaveAveragesEmpty_WhenNoDetail()
    {
        Add(true, null, null);

        MatchupDto matchup = await _service.DescribeAsync("puuid", "Ahri", "Zed", LaneRole.Mid, CancellationToken.None);

        Assert.Null(matchup.AverageKills);
        Assert.Null(matchup.AverageCreepScoreGapAt15);
    }

    private void Add(bool win, MatchDetails? details, int? gapAt15)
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
            Details = details,
            CreepScoreGapAt15 = gapAt15
        });
    }
}
