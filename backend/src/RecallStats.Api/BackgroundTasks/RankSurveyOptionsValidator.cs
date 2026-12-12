using Microsoft.Extensions.Options;

namespace RecallStats.Api.BackgroundTasks;

/// <summary>Vérifie au démarrage que le rythme du relevé est raisonnable.</summary>
public class RankSurveyOptionsValidator : IValidateOptions<RankSurveyOptions>
{
    private const int MaxIntervalMinutes = 24 * 60;

    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, RankSurveyOptions options)
    {
        return options.IntervalMinutes is < 1 or > MaxIntervalMinutes
            ? ValidateOptionsResult.Fail("RankSurvey:IntervalMinutes doit être compris entre 1 et 1440.")
            : ValidateOptionsResult.Success;
    }
}
