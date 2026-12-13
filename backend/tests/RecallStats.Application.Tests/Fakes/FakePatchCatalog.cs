using RecallStats.Application.Interfaces;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Faux patchs du jeu, sans appeler Data Dragon.</summary>
public class FakePatchCatalog : IPatchCatalog
{
    private static readonly IReadOnlyList<string> _patches = new List<string> { "16.24", "16.23", "16.22", "16.21" };

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetRecentAsync(int count, CancellationToken ct)
    {
        IReadOnlyList<string> recent = _patches.Take(count).ToList();
        return Task.FromResult(recent);
    }
}
