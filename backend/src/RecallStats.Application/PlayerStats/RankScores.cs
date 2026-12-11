using RecallStats.Application.Dtos;

namespace RecallStats.Application.PlayerStats;

/// <summary>Place chaque rang sur une échelle continue, pour tracer une courbe sans rupture d'une division à l'autre.</summary>
/// <remarks>Une division vaut 100 points, un palier 400 ; à partir de Master, les LP s'ajoutent sans division.</remarks>
public static class RankScores
{
    /// <summary>Points d'une division sur l'échelle.</summary>
    public const int DivisionSize = 100;

    private const int TierSize = 400;

    private static readonly IReadOnlyList<string> _tiers = new List<string>
    {
        "IRON", "BRONZE", "SILVER", "GOLD", "PLATINUM", "EMERALD", "DIAMOND"
    };

    private static readonly IReadOnlyList<string> _divisions = new List<string> { "IV", "III", "II", "I" };

    /// <summary>Début de Master sur l'échelle, juste après Diamant I 100 LP.</summary>
    public static int ApexStart => _tiers.Count * TierSize;

    /// <summary>Position d'un rang sur l'échelle.</summary>
    /// <param name="tier">Palier au format Riot.</param>
    /// <param name="division">Division au format Riot.</param>
    /// <param name="leaguePoints">LP.</param>
    /// <returns>La position, croissante avec le rang.</returns>
    public static int Score(string tier, string division, int leaguePoints)
    {
        int tierIndex = IndexOf(_tiers, tier);
        if (tierIndex < 0)
        {
            return ApexStart + leaguePoints;
        }

        return (tierIndex * TierSize) + (Math.Max(IndexOf(_divisions, division), 0) * DivisionSize) + leaguePoints;
    }

    /// <summary>Repères de l'axe : chaque division traversée par la courbe, et Master si la courbe l'atteint.</summary>
    /// <param name="minScore">Position la plus basse de la courbe.</param>
    /// <param name="maxScore">Position la plus haute de la courbe.</param>
    /// <returns>Les repères, du plus bas au plus haut.</returns>
    public static List<RankAxisMarkDto> AxisMarks(int minScore, int maxScore)
    {
        List<RankAxisMarkDto> marks = new List<RankAxisMarkDto>();
        int start = Math.Min(minScore, ApexStart) / DivisionSize * DivisionSize;
        for (int score = start; score <= maxScore && score < ApexStart; score += DivisionSize)
        {
            int tierIndex = score / TierSize;
            int divisionIndex = score % TierSize / DivisionSize;
            marks.Add(new RankAxisMarkDto(RankLabels.Rank(_tiers[tierIndex], _divisions[divisionIndex]), score));
        }

        if (maxScore >= ApexStart)
        {
            marks.Add(new RankAxisMarkDto(RankLabels.Rank("MASTER", string.Empty), ApexStart));
        }

        return marks;
    }

    private static int IndexOf(IReadOnlyList<string> values, string value)
    {
        for (int i = 0; i < values.Count; i++)
        {
            if (string.Equals(values[i], value, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }
}
