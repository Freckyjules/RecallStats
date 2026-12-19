using RecallStats.Application.Dtos;

namespace RecallStats.Application.PlayerStats;

/// <summary>Retire d'un historique lu ailleurs les points qui ne sont pas des rangs réellement tenus.</summary>
public static class RankImportCleaning
{
    // Une partie ne fait pas bouger d'autant : au-delà, un retour exact au rang de départ trahit un relevé faux.
    private const int ImpossibleJump = 150;

    // Le site note chaque changement en deux points collés : l'ancien rang, puis le nouveau.
    private static readonly TimeSpan _sameMoment = TimeSpan.FromMilliseconds(1);

    /// <summary>Garde un point par moment, sans les allers-retours impossibles.</summary>
    /// <param name="points">Les points d'une file, dans n'importe quel ordre.</param>
    /// <returns>Les points gardés, du plus ancien au plus récent.</returns>
    public static List<ImportedRankDto> Clean(IReadOnlyList<ImportedRankDto> points)
    {
        List<ImportedRankDto> ordered = points.OrderBy(p => p.RecordedAt).ToList();
        List<ImportedRankDto> kept = new List<ImportedRankDto>();
        for (int i = 0; i < ordered.Count; i++)
        {
            if (i + 1 < ordered.Count && ordered[i + 1].RecordedAt - ordered[i].RecordedAt <= _sameMoment)
            {
                continue;
            }

            ImportedRankDto point = ordered[i];
            if (kept.Count >= 2 && IsSameRank(kept[^2], point) && Math.Abs(Score(kept[^1]) - Score(point)) > ImpossibleJump)
            {
                kept.RemoveAt(kept.Count - 1);
                continue;
            }

            kept.Add(point);
        }

        return kept;
    }

    private static bool IsSameRank(ImportedRankDto first, ImportedRankDto second) =>
        first.Tier == second.Tier && first.Division == second.Division && first.LeaguePoints == second.LeaguePoints;

    private static int Score(ImportedRankDto point) => RankScores.Score(point.Tier, point.Division, point.LeaguePoints);
}
