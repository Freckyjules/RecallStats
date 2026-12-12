namespace RecallStats.Application.PlayerStats;

/// <summary>Granularité de la courbe d'évolution du rang.</summary>
public enum RankHistoryView
{
    /// <summary>Un point par relevé, après chaque partie. Affichage par défaut.</summary>
    PerGame,

    /// <summary>Un point par jour joué, avec le rang de fin de journée.</summary>
    PerDay
}
