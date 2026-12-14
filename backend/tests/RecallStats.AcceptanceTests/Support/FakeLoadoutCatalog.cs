using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux catalogue : quelques runes et sorts d'invocateur, sans appeler Data Dragon.</summary>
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

    /// <summary>Retrouve le numéro d'une rune par son nom.</summary>
    /// <param name="name">Le nom français.</param>
    /// <returns>Le numéro.</returns>
    public static int RuneOf(string name) => _runes.Single(r => r.Value.Name == name).Key;

    /// <summary>Retrouve le numéro d'un sort d'invocateur par son nom.</summary>
    /// <param name="name">Le nom français.</param>
    /// <returns>Le numéro.</returns>
    public static int SpellOf(string name) => _spells.Single(s => s.Value.Name == name).Key;

    /// <inheritdoc />
    public Task<IReadOnlyDictionary<int, IconDto>> GetRunesAsync(CancellationToken ct) => Task.FromResult(_runes);

    /// <inheritdoc />
    public Task<IReadOnlyDictionary<int, IconDto>> GetSummonerSpellsAsync(CancellationToken ct) => Task.FromResult(_spells);
}
