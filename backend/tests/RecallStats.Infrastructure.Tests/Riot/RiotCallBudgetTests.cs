using Microsoft.Extensions.Time.Testing;
using RecallStats.Infrastructure.Riot;

namespace RecallStats.Infrastructure.Tests.Riot;

/// <summary>Tests du partage des appels entre les joueurs suivis et les lectures de fond par <see cref="RiotCallBudget"/>.</summary>
public class RiotCallBudgetTests
{
    private const string Europe = "europe.api.riotgames.com";

    private readonly FakeTimeProvider _time;
    private readonly RiotCallBudget _budget;

    /// <summary>Prépare un compteur à zéro.</summary>
    public RiotCallBudgetTests()
    {
        _time = new FakeTimeProvider();
        _budget = new RiotCallBudget(_time);
    }

    /// <summary>La limite d'un hôte ne touche ni les autres régions, ni les appels de plateforme, et se libère avec le temps.</summary>
    [Fact]
    public void CanReadItems_ShouldBeLimitedPerHost_AndRecoverWithTime()
    {
        Record(95, false);

        Assert.False(_budget.CanReadItems("EUW"));
        Assert.True(_budget.CanReadItems("KR"));
        Assert.True(_budget.CanReadPlayers("EUW"));
        _time.Advance(TimeSpan.FromSeconds(126));
        Assert.True(_budget.CanReadItems("EUW"));
    }

    /// <summary>Dans une région utilisée par un joueur suivi, la moitié des appels lui reste réservée, même quand il n'appelle plus.</summary>
    [Fact]
    public void CanReadItems_ShouldAlwaysKeepHalf_WhereATrackedPlayerPlays()
    {
        Record(1, true);
        _time.Advance(TimeSpan.FromMinutes(10));
        Record(49, false);
        bool before = _budget.CanReadItems("EUW");
        Record(1, false);

        Assert.True(before);
        Assert.False(_budget.CanReadItems("EUW"));
    }

    /// <summary>La recherche s'arrête avant la limite, pour laisser de quoi afficher un nouveau matchup.</summary>
    [Fact]
    public void CanSearchMatches_ShouldStopBeforeItems()
    {
        Record(70, false);

        Assert.False(_budget.CanSearchMatches("EUW"));
        Assert.True(_budget.CanReadItems("EUW"));
    }

    /// <summary>La lecture « Master + » a la même part que la recherche des spécialistes : aucune des deux ne prive l'autre.</summary>
    [Fact]
    public void CanSweepMatches_ShouldShareTheSearchPart()
    {
        // 70 % des 95 appels d'une région sans joueur suivi : 66 passent encore, pas 67.
        Record(66, false);
        bool before = _budget.CanSweepMatches("EUW");
        Record(1, false);

        Assert.True(before && _budget.CanSearchMatches("KR"));
        Assert.False(_budget.CanSweepMatches("EUW"));
        Assert.False(_budget.CanSearchMatches("EUW"));
    }

    private void Record(int count, bool isPriority)
    {
        for (int i = 0; i < count; i++)
        {
            _budget.Record(Europe, isPriority);
        }
    }
}
