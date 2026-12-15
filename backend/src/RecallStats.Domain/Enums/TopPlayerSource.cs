namespace RecallStats.Domain.Enums;

/// <summary>Joueurs dont on montre les objets sur un matchup.</summary>
public enum TopPlayerSource
{
    /// <summary>Spécialistes du champion, classés Diamant I et plus.</summary>
    Specialists,

    /// <summary>Tous les joueurs Master, Grand Maître et Challenger, spécialistes ou non.</summary>
    Master
}
