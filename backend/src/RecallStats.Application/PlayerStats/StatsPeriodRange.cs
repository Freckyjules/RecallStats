using RecallStats.Application.Common;

namespace RecallStats.Application.PlayerStats;

/// <summary>Règles communes des périodes : validation et intervalle de temps correspondant.</summary>
public static class StatsPeriodRange
{
    private const int LastDaysCount = 30;

    /// <summary>Vérifie qu'une période entre deux dates a ses deux dates, dans le bon ordre.</summary>
    /// <param name="period">La période choisie.</param>
    /// <param name="from">Premier jour, pour une période entre deux dates.</param>
    /// <param name="to">Dernier jour, pour une période entre deux dates.</param>
    /// <returns><see cref="Error.None"/> si la période est valide, sinon l'erreur à afficher.</returns>
    public static Error Validate(StatsPeriod period, DateOnly? from, DateOnly? to)
    {
        if (period != StatsPeriod.Custom)
        {
            return Error.None;
        }

        if (from is null || to is null)
        {
            return PlayerStatsErrors.MissingDates;
        }

        return to < from ? PlayerStatsErrors.InvalidPeriod : Error.None;
    }

    /// <summary>Intervalle de temps d'une période ; les dates s'entendent dans le fuseau du joueur.</summary>
    /// <param name="period">La période choisie, déjà validée.</param>
    /// <param name="from">Premier jour inclus, pour une période entre deux dates.</param>
    /// <param name="to">Dernier jour inclus, pour une période entre deux dates.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    /// <returns>Le début inclus et la fin exclue, ou <c>null</c> pour la saison en cours.</returns>
    public static (DateTimeOffset From, DateTimeOffset To)? Interval(StatsPeriod period, DateOnly? from, DateOnly? to, TimeProvider timeProvider)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();

        // La fin est exclue : une minute de marge garde un relevé ou une partie qui date de cet instant même.
        return period switch
        {
            StatsPeriod.Last30Days => (now.AddDays(-LastDaysCount), now.AddMinutes(1)),
            StatsPeriod.Custom when from is DateOnly first && to is DateOnly last => (StartOfDay(first, timeProvider), StartOfDay(last.AddDays(1), timeProvider)),
            _ => null
        };
    }

    /// <summary>Intervalle de temps d'une période, saison en cours comprise.</summary>
    /// <param name="period">La période choisie, déjà validée.</param>
    /// <param name="from">Premier jour inclus, pour une période entre deux dates.</param>
    /// <param name="to">Dernier jour inclus, pour une période entre deux dates.</param>
    /// <param name="seasonStart">Premier jour de la saison en cours.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    /// <returns>Le début inclus et la fin exclue.</returns>
    public static (DateTimeOffset From, DateTimeOffset To) IntervalWithSeason(StatsPeriod period, DateOnly? from, DateOnly? to, DateOnly seasonStart, TimeProvider timeProvider)
    {
        return Interval(period, from, to, timeProvider) ?? (StartOfDay(seasonStart, timeProvider), timeProvider.GetUtcNow().AddMinutes(1));
    }

    /// <summary>Jour d'un moment dans le fuseau du joueur.</summary>
    /// <param name="moment">Le moment.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    /// <returns>Le jour local.</returns>
    public static DateOnly LocalDate(DateTimeOffset moment, TimeProvider timeProvider)
    {
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, timeProvider.LocalTimeZone).DateTime);
    }

    private static DateTimeOffset StartOfDay(DateOnly day, TimeProvider timeProvider)
    {
        DateTime local = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, timeProvider.LocalTimeZone), TimeSpan.Zero);
    }
}
