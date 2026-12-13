using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux catalogue : quelques champions, sans appeler Data Dragon.</summary>
public class FakeChampionCatalog : IChampionCatalog
{
    private static readonly IReadOnlyList<ChampionDto> _champions = new List<string>
    {
        "Ahri", "Caitlyn", "Garen", "Jinx", "LeeSin", "Leona", "Lux", "Zed"
    }.Select((id, index) => new ChampionDto { Id = id, Key = index + 1, Name = id == "LeeSin" ? "Lee Sin" : id }).ToList();

    /// <summary>Numéro d'un champion connu.</summary>
    /// <param name="championId">Le champion.</param>
    /// <returns>Son numéro.</returns>
    public static int KeyOf(string championId) => _champions.Single(c => c.Id == championId).Key;

    /// <inheritdoc />
    public Task<IReadOnlyList<ChampionDto>> GetAllAsync(CancellationToken ct) => Task.FromResult(_champions);

    /// <inheritdoc />
    public Task<ChampionDto> GetAsync(string championId, CancellationToken ct)
    {
        ChampionDto? known = _champions.FirstOrDefault(c => string.Equals(c.Id, championId, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(known ?? new ChampionDto { Id = championId, Name = championId });
    }
}
