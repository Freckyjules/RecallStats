using System.Globalization;
using RecallStats.Domain.Enums;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Traduit les libellés écrits dans les scénarios (« Or II », « Solo/Duo », « 01/11/2026 ») en valeurs Riot.</summary>
public static class RankParser
{
    private static readonly IReadOnlyDictionary<string, string> _tiers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "Fer", "IRON" },
        { "Bronze", "BRONZE" },
        { "Argent", "SILVER" },
        { "Or", "GOLD" },
        { "Platine", "PLATINUM" },
        { "Émeraude", "EMERALD" },
        { "Diamant", "DIAMOND" },
        { "Master", "MASTER" },
        { "Grandmaster", "GRANDMASTER" },
        { "Challenger", "CHALLENGER" }
    };

    /// <summary>Palier et division Riot d'un rang écrit en français (« Or II », « Master »).</summary>
    /// <param name="label">Le rang écrit dans le scénario.</param>
    /// <returns>Le palier et la division ; Riot donne la division « I » aux paliers sans division.</returns>
    public static (string Tier, string Division) Rank(string label)
    {
        string[] parts = label.Split(' ');
        return (_tiers[parts[0]], parts.Length > 1 ? parts[1] : "I");
    }

    /// <summary>File écrite dans le scénario.</summary>
    /// <param name="label">« Solo/Duo » ou « Flex ».</param>
    /// <returns>La file.</returns>
    public static RankedQueue Queue(string label) => label == "Flex" ? RankedQueue.Flex : RankedQueue.SoloDuo;

    /// <summary>Type de partie écrit dans le scénario.</summary>
    /// <param name="label">« Solo/Duo », « Flex » ou « Normale ».</param>
    /// <returns>Le type de partie.</returns>
    public static MatchQueue MatchQueue(string label)
    {
        return label switch
        {
            "Flex" => Domain.Enums.MatchQueue.Flex,
            "Normale" => Domain.Enums.MatchQueue.Normal,
            _ => Domain.Enums.MatchQueue.SoloDuo
        };
    }

    /// <summary>Rôle écrit dans le scénario.</summary>
    /// <param name="label">« Top », « Jungle », « Mid », « ADC » ou « Support ».</param>
    /// <returns>Le rôle.</returns>
    public static LaneRole Role(string label) => Enum.Parse<LaneRole>(label, true);

    /// <summary>Date écrite dans le scénario au format JJ/MM/AAAA.</summary>
    /// <param name="text">La date.</param>
    /// <returns>Le jour correspondant.</returns>
    public static DateOnly Date(string text) => DateOnly.ParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

    /// <summary>Pourcentage écrit comme à l'écran (« 66,7 % »).</summary>
    /// <param name="winRate">Le pourcentage.</param>
    /// <returns>Le texte affiché.</returns>
    public static string Percentage(double winRate) => $"{winRate.ToString("0.0", CultureInfo.GetCultureInfo("fr-FR"))} %";
}
