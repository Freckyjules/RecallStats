using Microsoft.Extensions.Options;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Vérifie au démarrage que l'accès à l'API Riot est configuré.</summary>
public class RiotOptionsValidator : IValidateOptions<RiotOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, RiotOptions options)
    {
        List<string> failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            failures.Add("La clé Riot:ApiKey est absente : en développement, la définir avec « dotnet user-secrets set Riot:ApiKey <clé> » dans le projet RecallStats.Api.");
        }

        if (options.TimeoutSeconds <= 0)
        {
            failures.Add("Riot:TimeoutSeconds doit être strictement positif.");
        }

        return failures.Count > 0 ? ValidateOptionsResult.Fail(failures) : ValidateOptionsResult.Success;
    }
}
