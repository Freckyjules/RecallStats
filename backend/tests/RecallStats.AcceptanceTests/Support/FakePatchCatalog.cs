using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux patchs du jeu, sans appeler Data Dragon.</summary>
public class FakePatchCatalog : IPatchCatalog
{
    /// <summary>Patchs connus, du plus récent au plus ancien.</summary>
    public static readonly IReadOnlyList<string> Patches = new List<string> { "16.24", "16.23", "16.22", "16.21", "16.20" };

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetRecentAsync(int count, CancellationToken ct)
    {
        IReadOnlyList<string> recent = Patches.Take(count).ToList();
        return Task.FromResult(recent);
    }
}
