using RecallStats.Application.PlayerStats;

namespace RecallStats.Application.Tests.PlayerStats;

/// <summary>Tests des libellés de rang de <see cref="RankLabels"/>.</summary>
public class RankLabelsTests
{
    /// <summary>Le palier est traduit et suivi de sa division, sauf à partir de Master.</summary>
    /// <param name="tier">Palier au format Riot.</param>
    /// <param name="division">Division au format Riot.</param>
    /// <param name="expected">Libellé attendu.</param>
    [Theory]
    [InlineData("GOLD", "II", "Or II")]
    [InlineData("EMERALD", "IV", "Émeraude IV")]
    [InlineData("DIAMOND", "I", "Diamant I")]
    [InlineData("MASTER", "I", "Master")]
    [InlineData("GRANDMASTER", "I", "Grandmaster")]
    [InlineData("CHALLENGER", "I", "Challenger")]
    public void Rank_ShouldTranslateTier_AndHideDivisionFromMaster(string tier, string division, string expected)
    {
        string label = RankLabels.Rank(tier, division);

        Assert.Equal(expected, label);
    }
}
