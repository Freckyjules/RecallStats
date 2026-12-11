using RecallStats.Domain.Enums;

namespace RecallStats.Application.PlayerStats;

/// <summary>Libellés affichés pour les files et les rangs.</summary>
public static class RankLabels
{
    /// <summary>Libellé d'une file sans classement.</summary>
    public const string Unranked = "Non classé";

    private static readonly IReadOnlyDictionary<string, string> _tiers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "IRON", "Fer" },
        { "BRONZE", "Bronze" },
        { "SILVER", "Argent" },
        { "GOLD", "Or" },
        { "PLATINUM", "Platine" },
        { "EMERALD", "Émeraude" },
        { "DIAMOND", "Diamant" },
        { "MASTER", "Master" },
        { "GRANDMASTER", "Grandmaster" },
        { "CHALLENGER", "Challenger" }
    };

    // Les paliers sans division : Riot renvoie quand même « I », qui ne doit pas être affiché.
    private static readonly IReadOnlySet<string> _apexTiers = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "MASTER",
        "GRANDMASTER",
        "CHALLENGER"
    };

    /// <summary>Libellé d'un rang, sans les LP (ex. « Or II », « Master »).</summary>
    /// <param name="tier">Palier au format Riot (ex. <c>GOLD</c>).</param>
    /// <param name="division">Division au format Riot (ex. <c>II</c>).</param>
    /// <returns>Le libellé en français, ou le palier brut s'il est inconnu.</returns>
    public static string Rank(string tier, string division)
    {
        string name = _tiers.TryGetValue(tier, out string? label) ? label : tier;
        if (_apexTiers.Contains(tier) || string.IsNullOrEmpty(division))
        {
            return name;
        }

        return $"{name} {division}";
    }

    /// <summary>Libellé d'une file (ex. « Solo/Duo »).</summary>
    /// <param name="queue">La file.</param>
    /// <returns>Le libellé affiché.</returns>
    public static string Queue(RankedQueue queue) => queue == RankedQueue.SoloDuo ? "Solo/Duo" : "Flex";
}
