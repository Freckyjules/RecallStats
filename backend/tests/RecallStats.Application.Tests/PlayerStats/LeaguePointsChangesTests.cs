using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.PlayerStats;

/// <summary>Tests de <see cref="LeaguePointsChanges"/>.</summary>
public class LeaguePointsChangesTests
{
    private static readonly DateTimeOffset _start = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

    private readonly List<PlayedMatch> _matches;
    private readonly List<RankSnapshot> _snapshots;

    /// <summary>Prépare une file sans partie, avec un premier relevé à Or II 50 LP.</summary>
    public LeaguePointsChangesTests()
    {
        _matches = new List<PlayedMatch>();
        _snapshots = new List<RankSnapshot>();
        Record(0, "II", 50);
    }

    /// <summary>Le gain se calcule aussi en changeant de division.</summary>
    [Fact]
    public void ByMatch_ShouldCountAcrossDivisions()
    {
        Play("a", 30, true);
        Record(33, "II", 90);
        Play("b", 60, true);
        Record(63, "I", 12);
        Play("c", 90, false);
        Record(93, "II", 91);

        Assert.Equal(new Dictionary<string, int> { { "a", 40 }, { "b", 22 }, { "c", -21 } }, Changes());
    }

    /// <summary>Deux parties entre deux relevés : leurs LP sont mêlés, donc inconnus, et la suivante est de nouveau calculée.</summary>
    [Fact]
    public void ByMatch_ShouldSkipGames_WhenRankWasNotRecordedBetweenThem()
    {
        Play("a", 30, true);
        Play("b", 60, true);
        Record(63, "II", 90);
        Play("c", 90, false);
        Record(93, "II", 70);

        Assert.Equal(new Dictionary<string, int> { { "c", -20 } }, Changes());
    }

    /// <summary>Des LP perdus par inactivité entre deux parties ne sont comptés dans aucune des deux.</summary>
    [Fact]
    public void ByMatch_ShouldIgnoreDecay_BetweenGames()
    {
        Play("a", 30, true);
        Record(33, "II", 70);
        Record(50, "II", 20);
        Play("b", 60, true);
        Record(63, "II", 41);

        Assert.Equal(new Dictionary<string, int> { { "a", 20 }, { "b", 21 } }, Changes());
    }

    /// <summary>Un relevé importé daté un peu avant la fin de sa partie compte quand même après elle.</summary>
    [Fact]
    public void ByMatch_ShouldPlaceSnapshotAfterItsMatch_WhenItIsDatedTooEarly()
    {
        Play("a", 30, true);
        Record(28, "II", 70, "a");

        Assert.Equal(new Dictionary<string, int> { { "a", 20 } }, Changes());
    }

    /// <summary>Un écart dans le mauvais sens trahit un relevé manquant ; perdre 0 LP est possible.</summary>
    /// <param name="win">Le résultat.</param>
    /// <param name="leaguePoints">Les LP après la partie.</param>
    /// <param name="expected">Les LP attendus, <c>null</c> s'ils sont inconnus.</param>
    [Theory]
    [InlineData(true, 30, null)]
    [InlineData(false, 70, null)]
    [InlineData(false, 50, 0)]
    public void ByMatch_ShouldRejectImpossibleChange(bool win, int leaguePoints, int? expected)
    {
        Play("a", 30, win);
        Record(33, "II", leaguePoints);

        Assert.Equal(expected, Changes().TryGetValue("a", out int change) ? change : null);
    }

    /// <summary>Un remake ne rapporte rien et ne coupe pas le calcul de la partie suivante.</summary>
    [Fact]
    public void ByMatch_ShouldIgnoreRemakes()
    {
        Play("remake", 15, false);
        _matches[0].IsRemake = true;
        Play("a", 30, true);
        Record(33, "II", 70);

        Assert.Equal(new Dictionary<string, int> { { "a", 20 } }, Changes());
    }

    private IReadOnlyDictionary<string, int> Changes() => LeaguePointsChanges.ByMatch(_matches, _snapshots);

    private void Play(string id, int minute, bool win) => _matches.Add(new PlayedMatch { MatchId = id, Queue = MatchQueue.SoloDuo, GameEndAt = _start.AddMinutes(minute), Win = win });

    private void Record(int minute, string division, int leaguePoints, string? matchId = null)
    {
        _snapshots.Add(new RankSnapshot { Tier = "GOLD", Division = division, LeaguePoints = leaguePoints, RecordedAt = _start.AddMinutes(minute), MatchId = matchId });
    }
}
