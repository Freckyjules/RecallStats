namespace RecallStats.Application.PlayerStats;

/// <summary>Période sur laquelle sont comptées les victoires et les défaites.</summary>
public enum StatsPeriod
{
    /// <summary>Saison en cours : bilan donné directement par Riot. Période par défaut.</summary>
    Season,

    /// <summary>Les 30 derniers jours, jusqu'à maintenant.</summary>
    Last30Days,

    /// <summary>Entre deux dates choisies, bornes incluses.</summary>
    Custom
}
