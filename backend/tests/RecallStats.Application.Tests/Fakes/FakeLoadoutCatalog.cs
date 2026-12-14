using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Quelques runes et sorts d'invocateur, sans appeler Data Dragon.</summary>
public class FakeLoadoutCatalog : ILoadoutCatalog
{
    private static readonly IReadOnlyDictionary<int, IconDto> _runes = new Dictionary<int, IconDto>
    {
        { 8112, new IconDto { Name = "Électrocution" } },
        { 8010, new IconDto { Name = "Conquérant" } }
    };

    private static readonly IReadOnlyDictionary<int, IconDto> _spells = new Dictionary<int, IconDto>
    {
        { 4, new IconDto { Name = "Saut éclair" } },
        { 14, new IconDto { Name = "Embrasement" } }
    };

    /// <inheritdoc />
    public Task<IReadOnlyDictionary<int, IconDto>> GetRunesAsync(CancellationToken ct) => Task.FromResult(_runes);

    /// <inheritdoc />
    public Task<IReadOnlyDictionary<int, IconDto>> GetSummonerSpellsAsync(CancellationToken ct) => Task.FromResult(_spells);
}
