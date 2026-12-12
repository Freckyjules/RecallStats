using System.Globalization;
using System.Text;
using RecallStats.Application.Dtos;

namespace RecallStats.Application.Champions;

/// <summary>Recherche d'un champion par son nom, tolérante à la casse, aux accents et à la ponctuation.</summary>
public static class ChampionSearch
{
    /// <summary>Champions dont le nom contient le texte tapé, ceux qui commencent par lui en premier.</summary>
    /// <param name="champions">Tous les champions, déjà triés par nom.</param>
    /// <param name="text">Le texte tapé ; vide pour tous les champions.</param>
    /// <returns>Les champions trouvés.</returns>
    public static List<ChampionDto> Find(IReadOnlyList<ChampionDto> champions, string? text)
    {
        string searched = Simplify(text ?? string.Empty);

        // OrderBy est stable : à égalité, l'ordre alphabétique d'origine est gardé.
        return champions
            .Where(c => Simplify(c.Name).Contains(searched, StringComparison.Ordinal))
            .OrderBy(c => Simplify(c.Name).StartsWith(searched, StringComparison.Ordinal) ? 0 : 1)
            .ToList();
    }

    // « Kai'Sa », « Maître Yi » et « Dr. Mundo » se trouvent aussi en tapant « kaisa », « maitreyi » et « drmundo ».
    private static string Simplify(string text)
    {
        StringBuilder simplified = new StringBuilder();
        foreach (char character in text.Normalize(NormalizationForm.FormD))
        {
            if (char.IsLetterOrDigit(character) && CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                simplified.Append(char.ToLowerInvariant(character));
            }
        }

        return simplified.ToString();
    }
}
