using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Tests.Debriefs;

/// <summary>Tests des notes proposées de <see cref="DebriefSuggestions"/>.</summary>
public class DebriefSuggestionsTests
{
    private readonly List<DebriefCriterionDto> _criteria;

    /// <summary>Prépare les huit critères, sans proposition.</summary>
    public DebriefSuggestionsTests()
    {
        _criteria = DebriefCriteria.Describe();
    }

    /// <summary>Une phase part de 3, gagne un point par kill et par avance de 5 CS, en perd un par mort.</summary>
    [Fact]
    public void Fill_ShouldRatePhase_FromKillsDeathsAndCreepScoreGap()
    {
        LaneDuelDto duel = Duel(30, 15, 14);
        duel.Kills.Add(new LaneDuelKillDto { AtSeconds = 6 * 60, ByPlayer = true });
        duel.Kills.Add(new LaneDuelKillDto { AtSeconds = 7 * 60, ByPlayer = true });

        DebriefSuggestions.Fill(_criteria, duel, null, "Teemo");

        DebriefCriterionDto postSix = Get(DebriefCriteria.PostSix);
        Assert.Equal(5, postSix.Suggestion);
        Assert.Equal("2 kills sur Teemo, 14 CS d'avance", postSix.Reason);
    }

    /// <summary>La note ne descend jamais sous 0.</summary>
    [Fact]
    public void Fill_ShouldNotGoBelowZero_WhenPhaseIsLost()
    {
        LaneDuelDto duel = Duel(30, 3, -12);
        for (int i = 0; i < 4; i++)
        {
            duel.Kills.Add(new LaneDuelKillDto { AtSeconds = 60 + i, ByPlayer = false });
        }

        DebriefSuggestions.Fill(_criteria, duel, null, "Teemo");

        Assert.Equal(0, Get(DebriefCriteria.EarlyLane).Suggestion);
        Assert.Equal("4 morts face à Teemo, 12 CS de retard", Get(DebriefCriteria.EarlyLane).Reason);
    }

    /// <summary>La gestion des vagues suit l'écart de CS à 15 min, par paliers.</summary>
    /// <param name="gap">L'écart de CS.</param>
    /// <param name="expected">La note attendue.</param>
    [Theory]
    [InlineData(-25, 1)]
    [InlineData(-10, 2)]
    [InlineData(0, 3)]
    [InlineData(10, 4)]
    [InlineData(25, 5)]
    public void Fill_ShouldRateWaves_FromGapAtFifteenMinutes(int gap, int expected)
    {
        DebriefSuggestions.Fill(_criteria, Duel(30, 15, gap), null, "Teemo");

        Assert.Equal(expected, Get(DebriefCriteria.WaveManagement).Suggestion);
    }

    /// <summary>Le scaling n'est pas proposé avant 30 min, et le plaisir de jeu jamais.</summary>
    [Fact]
    public void Fill_ShouldNotPropose_ScalingBeforeThirtyMinutesNorEnjoyment()
    {
        DebriefSuggestions.Fill(_criteria, Duel(27, 15, 0), new MatchDetails { DurationSeconds = 27 * 60, KillParticipation = 59 }, "Teemo");

        Assert.Null(Get(DebriefCriteria.Scaling).Suggestion);
        Assert.Equal("Partie terminée à 27 min : pas de proposition", Get(DebriefCriteria.Scaling).Reason);
        Assert.Null(Get(DebriefCriteria.Enjoyment).Suggestion);
        Assert.Equal(3, Get(DebriefCriteria.Teamfights).Suggestion);
    }

    /// <summary>Seuls les kills sans aide comptent pour les engagements.</summary>
    [Fact]
    public void Fill_ShouldRateAllIn_FromSoloKillsOnly()
    {
        LaneDuelDto duel = Duel(30, 15, 0);
        duel.Kills.Add(new LaneDuelKillDto { AtSeconds = 600, ByPlayer = true, IsSolo = true });
        duel.Kills.Add(new LaneDuelKillDto { AtSeconds = 700, ByPlayer = true, IsSolo = false });

        DebriefSuggestions.Fill(_criteria, duel, null, "Teemo");

        Assert.Equal(4, Get(DebriefCriteria.AllIn).Suggestion);
        Assert.Equal("1 kill et 0 mort en un contre un", Get(DebriefCriteria.AllIn).Reason);
    }

    private DebriefCriterionDto Get(string key) => _criteria.Single(c => c.Key == key);

    // Un niveau par minute ; l'écart de CS n'apparaît qu'à la minute donnée.
    private static LaneDuelDto Duel(int minutes, int gapMinute, int gap)
    {
        LaneDuelDto duel = new LaneDuelDto();
        for (int minute = 0; minute <= minutes; minute++)
        {
            duel.Frames.Add(new LaneDuelFrameDto
            {
                Minute = minute,
                PlayerLevel = Math.Min(18, minute + 1),
                PlayerCreepScore = minute * 8,
                OpponentCreepScore = minute == gapMinute ? minute * 8 - gap : minute * 8
            });
        }

        return duel;
    }
}
