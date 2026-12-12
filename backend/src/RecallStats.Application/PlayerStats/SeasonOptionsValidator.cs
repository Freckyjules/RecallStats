using Microsoft.Extensions.Options;

namespace RecallStats.Application.PlayerStats;

/// <summary>Vérifie au démarrage que le début de la saison est configuré.</summary>
public class SeasonOptionsValidator : IValidateOptions<SeasonOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, SeasonOptions options)
    {
        return options.Start == DateOnly.MinValue
            ? ValidateOptionsResult.Fail("Season:Start est absent : indiquer le premier jour de la saison classée en cours (AAAA-MM-JJ) dans appsettings.json.")
            : ValidateOptionsResult.Success;
    }
}
