using RecallStats.Application.Champions;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Tests.Champions;

/// <summary>Tests de la recherche de champion de <see cref="ChampionSearch"/>.</summary>
public class ChampionSearchTests
{
    private readonly IReadOnlyList<ChampionDto> _champions;

    /// <summary>Prépare quelques champions aux noms piégeux, par ordre alphabétique.</summary>
    public ChampionSearchTests()
    {
        _champions = new List<string> { "Ahri", "Dr. Mundo", "Kai'Sa", "Maître Yi", "Sahrazad", "Zed" }
            .Select(name => new ChampionDto { Id = name, Name = name })
            .ToList();
    }

    /// <summary>La casse, les accents, les espaces et la ponctuation ne comptent pas.</summary>
    /// <param name="text">Le texte tapé.</param>
    /// <param name="expected">Le premier champion attendu.</param>
    [Theory]
    [InlineData("ah", "Ahri")]
    [InlineData("KAISA", "Kai'Sa")]
    [InlineData("maitre yi", "Maître Yi")]
    [InlineData("mundo", "Dr. Mundo")]
    public void Find_ShouldIgnoreCaseAccentsAndPunctuation(string text, string expected)
    {
        List<ChampionDto> found = ChampionSearch.Find(_champions, text);

        Assert.Equal(expected, found[0].Name);
    }

    /// <summary>Les noms qui commencent par le texte passent avant ceux qui le contiennent.</summary>
    [Fact]
    public void Find_ShouldPutNamesStartingWithTextFirst()
    {
        List<ChampionDto> found = ChampionSearch.Find(_champions, "ah");

        Assert.Equal(new[] { "Ahri", "Sahrazad" }, found.Select(c => c.Name));
    }
}
