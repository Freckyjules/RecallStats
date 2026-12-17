using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Tests.Debriefs;

/// <summary>Tests de l'historique d'un matchup de <see cref="DebriefHistory"/>.</summary>
public class DebriefHistoryTests
{
    /// <summary>Les débriefs et leurs résultats sont comptés ; une note absente ne pèse pas dans la moyenne.</summary>
    [Fact]
    public void Of_ShouldAverageGivenRatingsOnly()
    {
        List<GameDebrief> debriefs = new List<GameDebrief>
        {
            new GameDebrief { Win = true, Ratings = new DebriefRatings { AllIn = 4, Scaling = 4 } },
            new GameDebrief { Win = false, Ratings = new DebriefRatings { AllIn = 2 } },
            new GameDebrief { Win = true, Ratings = new DebriefRatings { AllIn = 3 } }
        };

        DebriefHistoryDto history = DebriefHistory.Of(debriefs);

        Assert.Equal((3, 2, 1), (history.Count, history.Wins, history.Losses));
        Assert.Equal(3.0, Average(history, DebriefCriteria.AllIn));
        Assert.Equal(4.0, Average(history, DebriefCriteria.Scaling));
        Assert.Null(Average(history, DebriefCriteria.Enjoyment));
    }

    private static double? Average(DebriefHistoryDto history, string key) => history.Averages.Single(a => a.Key == key).Average;
}
