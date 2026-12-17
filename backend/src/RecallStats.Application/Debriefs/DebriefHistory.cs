using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Debriefs;

/// <summary>Calcule l'historique d'un matchup à partir de ses débriefs.</summary>
public static class DebriefHistory
{
    /// <summary>Compte les débriefs et leurs résultats, et fait la moyenne de chaque critère sur les seules notes données.</summary>
    /// <param name="debriefs">Les débriefs du matchup.</param>
    /// <returns>L'historique.</returns>
    public static DebriefHistoryDto Of(IReadOnlyList<GameDebrief> debriefs)
    {
        List<IReadOnlyList<int?>> ratings = debriefs.Select(d => DebriefRatingScale.All(d.Ratings)).ToList();
        List<DebriefCriterionDto> criteria = DebriefCriteria.Describe();
        DebriefHistoryDto history = new DebriefHistoryDto
        {
            Count = debriefs.Count,
            Wins = debriefs.Count(d => d.Win),
            Losses = debriefs.Count(d => !d.Win)
        };
        for (int i = 0; i < criteria.Count; i++)
        {
            List<int> given = ratings.Select(r => r[i]).OfType<int>().ToList();
            history.Averages.Add(new DebriefAverageDto
            {
                Key = criteria[i].Key,
                Label = criteria[i].Label,
                Average = given.Count == 0 ? null : given.Average()
            });
        }

        return history;
    }
}
