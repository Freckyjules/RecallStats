using RecallStats.Application.Common;

namespace RecallStats.Application.PlayerStats;

/// <summary>Erreurs métier liées aux statistiques du joueur.</summary>
public static class PlayerStatsErrors
{
    /// <summary>La date de fin choisie précède la date de début.</summary>
    public static readonly Error InvalidPeriod =
        Error.Validation("PlayerStats.InvalidPeriod", "La date de fin doit être après la date de début");

    /// <summary>Une période entre deux dates a été demandée sans l'une des deux dates.</summary>
    public static readonly Error MissingDates =
        Error.Validation("PlayerStats.MissingDates", "Choisissez une date de début et une date de fin");
}
