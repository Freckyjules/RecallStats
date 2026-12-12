using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;

namespace RecallStats.Application.Tests.PlayerStats;

/// <summary>Tests de l'échelle continue des rangs de <see cref="RankScores"/>.</summary>
public class RankScoresTests
{
    /// <summary>Une montée de division place le point au-dessus du précédent, même avec moins de LP.</summary>
    [Fact]
    public void Score_ShouldBeHigher_WhenPromotedWithFewerLeaguePoints()
    {
        int before = RankScores.Score("GOLD", "III", 90);

        int after = RankScores.Score("GOLD", "II", 10);

        Assert.Equal(20, after - before);
    }

    /// <summary>À partir de Master, les LP prolongent l'échelle au-dessus de Diamant I.</summary>
    [Fact]
    public void Score_ShouldContinueAboveDiamond_WhenTierIsMaster()
    {
        int diamond = RankScores.Score("DIAMOND", "I", 75);

        int master = RankScores.Score("MASTER", "I", 30);

        Assert.Equal(RankScores.ApexStart + 30, master);
        Assert.True(master > diamond);
    }

    /// <summary>L'axe affiche chaque division traversée par la courbe.</summary>
    [Fact]
    public void AxisMarks_ShouldListEachDivisionCrossed()
    {
        List<RankAxisMarkDto> marks = RankScores.AxisMarks(RankScores.Score("GOLD", "III", 90), RankScores.Score("GOLD", "II", 10));

        Assert.Equal(new[] { "Or III", "Or II" }, marks.Select(m => m.Label));
    }

    /// <summary>L'axe ajoute Master quand la courbe l'atteint.</summary>
    [Fact]
    public void AxisMarks_ShouldEndWithMaster_WhenCurveReachesMaster()
    {
        List<RankAxisMarkDto> marks = RankScores.AxisMarks(RankScores.Score("DIAMOND", "I", 60), RankScores.Score("MASTER", "I", 20));

        Assert.Equal(new[] { "Diamant I", "Master" }, marks.Select(m => m.Label));
    }
}
