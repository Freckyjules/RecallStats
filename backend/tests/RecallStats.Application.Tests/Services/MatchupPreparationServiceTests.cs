using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.MatchupNotes;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la préparation d'un matchup par <see cref="MatchupPreparationService"/>.</summary>
public class MatchupPreparationServiceTests
{
    private readonly FakeRequestedPlayer _device;
    private readonly FakePlayedMatchRepository _matches;
    private readonly FakeMatchupNoteRepository _notes;
    private readonly MatchupPreparationService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est affiché, sans aucune partie.</summary>
    public MatchupPreparationServiceTests()
    {
        _device = new FakeRequestedPlayer { Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" } };
        _matches = new FakePlayedMatchRepository();
        _notes = new FakeMatchupNoteRepository();
        _service = new MatchupPreparationService(_device, _matches, _notes, new FakeChampionCatalog());
    }

    /// <summary>Le plus joué vient en premier, la liste s'arrête au nombre demandé et annonce la suite.</summary>
    [Fact]
    public async Task GetOverviewAsync_ShouldLimitMostPlayed_AndTellWhenThereIsMore()
    {
        Play("Ahri", "Lux", 1, 1);
        Play("Ahri", "Zed", 3, 1);
        Play("Ahri", "Garen", 2, 1);

        MatchupOverviewDto two = await OverviewAsync(2);
        MatchupOverviewDto all = await OverviewAsync(3);

        Assert.Equal(new[] { "Zed", "Garen" }, two.MostPlayed.Select(m => m.Opponent.Name));
        Assert.True(two.HasMore);
        Assert.False(all.HasMore);
    }

    /// <summary>Un champion écrit avec deux casses par Riot ne donne qu'un seul matchup.</summary>
    [Fact]
    public async Task GetOverviewAsync_ShouldMergeMatchups_WhenRiotChangesCasing()
    {
        Play("Ahri", "LeeSin", 3, 1);
        Play("Ahri", "leesin", 2, 0);

        MatchupSummaryDto matchup = Assert.Single((await OverviewAsync(10)).MostPlayed);

        Assert.Equal(5, matchup.Games);
        Assert.Equal(20, matchup.WinRate);
    }

    /// <summary>Un matchup à 50 % n'est ni difficile, ni un point fort, et cinq parties suffisent pour juger.</summary>
    /// <param name="games">Parties jouées.</param>
    /// <param name="wins">Victoires.</param>
    /// <param name="difficult">Matchups difficiles attendus.</param>
    /// <param name="strengths">Points forts attendus.</param>
    [Theory]
    [InlineData(5, 2, 1, 0)]
    [InlineData(5, 3, 0, 1)]
    [InlineData(6, 3, 0, 0)]
    [InlineData(4, 0, 0, 0)]
    [InlineData(4, 4, 0, 0)]
    public async Task GetOverviewAsync_ShouldJudgeFromFiveGames(int games, int wins, int difficult, int strengths)
    {
        Play("Ahri", "Zed", games, wins);

        MatchupOverviewDto overview = await OverviewAsync(10);

        Assert.Equal(difficult, overview.Difficult.Count);
        Assert.Equal(strengths, overview.Strengths.Count);
    }

    /// <summary>Seuls les quatre matchups les plus difficiles sont montrés, le pire d'abord.</summary>
    [Fact]
    public async Task GetOverviewAsync_ShouldShowFourWorst_WorstFirst()
    {
        string[] opponents = { "Zed", "Lux", "Garen", "Jinx", "Leona" };
        for (int wins = 0; wins < opponents.Length; wins++)
        {
            Play("Ahri", opponents[wins], 10, wins);
        }

        MatchupOverviewDto overview = await OverviewAsync(10);

        Assert.Equal(opponents.Take(4), overview.Difficult.Select(m => m.Opponent.Name));
    }

    /// <summary>Les remakes ne comptent pas, ni les notes d'un autre rôle ou d'un autre compte.</summary>
    [Fact]
    public async Task GetOverviewAsync_ShouldIgnoreRemakesAndForeignNotes()
    {
        Play("Ahri", "Zed", 2, 1);
        Play("Ahri", "Zed", 3, 3, isRemake: true);
        AddNote("puuid", LaneRole.Mid);
        AddNote("puuid", LaneRole.Top);
        AddNote("autre", LaneRole.Mid);

        MatchupSummaryDto matchup = Assert.Single((await OverviewAsync(10)).MostPlayed);

        Assert.Equal(2, matchup.Games);
        Assert.Equal(1, matchup.NotesCount);
    }

    /// <summary>Le meilleur pourcentage passe devant, sauf pour un champion joué moins de trois fois.</summary>
    [Fact]
    public async Task GetAgainstAsync_ShouldRankChampions_RarelyPlayedLast()
    {
        Play("Ahri", "Zed", 5, 2);
        Play("Lux", "Zed", 3, 2);
        Play("Garen", "Zed", 2, 2);
        Play("Jinx", "Zed", 5, 5, LaneRole.Top);

        Result<IReadOnlyList<MatchupSummaryDto>> result = await _service.GetAgainstAsync(new OpponentQueryDto { OpponentId = "zed", Role = LaneRole.Mid }, CancellationToken.None);

        Assert.Equal(new[] { "Lux", "Ahri", "Garen" }, result.Value.Select(m => m.Champion.Name));
    }

    /// <summary>Un adversaire qui n'existe pas est refusé.</summary>
    [Fact]
    public async Task GetAgainstAsync_ShouldFail_WhenOpponentIsUnknown()
    {
        Result<IReadOnlyList<MatchupSummaryDto>> result = await _service.GetAgainstAsync(new OpponentQueryDto { OpponentId = "Inconnu" }, CancellationToken.None);

        Assert.Equal(MatchupNoteErrors.UnknownChampion, result.Error);
    }

    /// <summary>Sans compte affiché, rien n'est calculé.</summary>
    [Fact]
    public async Task GetOverviewAsync_ShouldFail_WhenNoAccountIsDisplayed()
    {
        _device.Account = null;

        Result<MatchupOverviewDto> result = await _service.GetOverviewAsync(new MatchupOverviewQueryDto(), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    private async Task<MatchupOverviewDto> OverviewAsync(int count)
    {
        return (await _service.GetOverviewAsync(new MatchupOverviewQueryDto { Count = count }, CancellationToken.None)).Value;
    }

    private void Play(string champion, string opponent, int games, int wins, LaneRole role = LaneRole.Mid, bool isRemake = false)
    {
        for (int i = 0; i < games; i++)
        {
            _matches.Matches.Add(new PlayedMatch
            {
                MatchId = $"EUW1_{_matches.Matches.Count}",
                Puuid = "puuid",
                Role = role,
                Win = i < wins,
                IsRemake = isRemake,
                ChampionName = champion,
                OpponentChampionName = opponent
            });
        }
    }

    private void AddNote(string puuid, LaneRole role) => _notes.Notes.Add(new MatchupNote { Puuid = puuid, ChampionId = "Ahri", OpponentId = "Zed", Role = role, Text = "note" });
}
