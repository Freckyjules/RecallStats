using RecallStats.Domain.Enums;

namespace RecallStats.Application.PlayerStats;

/// <summary>Libellés affichés pour les rôles.</summary>
public static class RoleLabels
{
    private static readonly IReadOnlyList<LaneRole> _all = new List<LaneRole>
    {
        LaneRole.Top, LaneRole.Jungle, LaneRole.Mid, LaneRole.Adc, LaneRole.Support
    };

    /// <summary>Les cinq rôles, dans l'ordre de la carte.</summary>
    public static IReadOnlyList<LaneRole> All
    {
        get { return _all; }
    }

    /// <summary>Libellé d'un rôle (ex. « Mid », « ADC »).</summary>
    /// <param name="role">Le rôle.</param>
    /// <returns>Le libellé affiché.</returns>
    public static string Of(LaneRole role) => role == LaneRole.Adc ? "ADC" : role.ToString();
}
