using RecallStats.Application.Common;
using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de <see cref="DebriefService"/>.</summary>
public class DebriefServiceTests
{
    private readonly FakeMatchupNoteRepository _notes;
    private readonly FakeGameDebriefRepository _debriefs;
    private readonly DebriefService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi et a gagné une partie Mordekaiser contre Teemo en Top.</summary>
    public DebriefServiceTests()
    {
        FakeRequestedPlayer accounts = new FakeRequestedPlayer();
        accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _notes = new FakeMatchupNoteRepository();
        _debriefs = new FakeGameDebriefRepository();
        FakePlayedMatchRepository matches = new FakePlayedMatchRepository();
        matches.Matches.Add(new PlayedMatch
        {
            MatchId = "EUW1_1",
            Puuid = "puuid",
            Queue = MatchQueue.SoloDuo,
            Role = LaneRole.Top,
            Win = true,
            ChampionName = "Mordekaiser",
            OpponentChampionName = "Teemo",
            GameEndAt = new DateTimeOffset(2026, 12, 12, 20, 0, 0, TimeSpan.Zero),
            Details = new MatchDetails { Kills = 7, Deaths = 3, Assists = 9, CreepScore = 214, DurationSeconds = 1620, Opponent = new OpponentDetails { CreepScore = 200 } }
        });
        _service = new DebriefService(
            accounts,
            _debriefs,
            _notes,
            matches,
            new FakeRankSnapshotRepository(),
            new FakeRiotStatsClient(),
            new FakeChampionCatalog(),
            new LiveGameTracker());
    }

    /// <summary>Le résumé reprend le score, les CS des deux joueurs et la durée de la partie.</summary>
    [Fact]
    public async Task GetAsync_ShouldSummarizeGame()
    {
        Result<DebriefDto> result = await _service.GetAsync("EUW1_1", CancellationToken.None);

        Assert.Equal("Teemo", result.Value.Game.Opponent.Id);
        Assert.Equal(new int?[] { 7, 3, 9, 214, 200, 1620 }, new[] { result.Value.Game.Kills, result.Value.Game.Deaths, result.Value.Game.Assists, result.Value.Game.CreepScore, result.Value.Game.OpponentCreepScore, result.Value.Game.DurationSeconds });
        Assert.False(result.Value.IsSaved);
    }

    /// <summary>Une fois enregistré, le débrief rend ses notes, et les huit critères restent dans l'ordre de l'écran.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnSavedRatingsAndCriteria_WhenSaved()
    {
        SaveDebriefRequestDto request = new SaveDebriefRequestDto { MatchId = "EUW1_1" };
        request.Ratings.Teamfights = 3;
        await _service.SaveAsync(request, CancellationToken.None);

        Result<DebriefDto> result = await _service.GetAsync("EUW1_1", CancellationToken.None);

        Assert.True(result.Value.IsSaved);
        Assert.Equal(3, result.Value.SavedRatings?.Teamfights);
        Assert.Null(result.Value.SavedRatings?.Enjoyment);
        Assert.Equal(8, result.Value.Criteria.Count);
        Assert.Equal(DebriefCriteria.Enjoyment, result.Value.Criteria[^1].Key);
    }

    /// <summary>Le point clé devient une note du matchup, datée de la partie.</summary>
    [Fact]
    public async Task SaveAsync_ShouldStoreKeyPointAsMatchupNote()
    {
        await _service.SaveAsync(new SaveDebriefRequestDto { MatchId = "EUW1_1", KeyPoint = "  Attendre la 6  " }, CancellationToken.None);

        MatchupNote note = Assert.Single(_notes.Notes);
        Assert.Equal("Attendre la 6", note.Text);
        Assert.Equal("EUW1_1", note.MatchId);
        Assert.Single(_debriefs.Debriefs);
    }

    /// <summary>Un débrief sans note ni point clé n'est pas enregistré.</summary>
    [Fact]
    public async Task SaveAsync_ShouldRefuse_WhenEmpty()
    {
        Result result = await _service.SaveAsync(new SaveDebriefRequestDto { MatchId = "EUW1_1", KeyPoint = "   " }, CancellationToken.None);

        Assert.Equal(DebriefErrors.Empty, result.Error);
        Assert.Empty(_debriefs.Debriefs);
    }

    /// <summary>Une note de 0 suffit pour enregistrer : c'est une vraie note, pas une absence de note.</summary>
    [Fact]
    public async Task SaveAsync_ShouldAcceptZero_AsRealRating()
    {
        SaveDebriefRequestDto request = new SaveDebriefRequestDto { MatchId = "EUW1_1" };
        request.Ratings.EarlyLane = 0;

        Result result = await _service.SaveAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, Assert.Single(_debriefs.Debriefs).Ratings.EarlyLane);
        Assert.Empty(_notes.Notes);
    }

    /// <summary>Une note hors de l'échelle de 0 à 5 est refusée.</summary>
    [Fact]
    public async Task SaveAsync_ShouldRefuse_WhenRatingIsOutOfScale()
    {
        SaveDebriefRequestDto request = new SaveDebriefRequestDto { MatchId = "EUW1_1" };
        request.Ratings.AllIn = 6;

        Result result = await _service.SaveAsync(request, CancellationToken.None);

        Assert.Equal(DebriefErrors.InvalidRating, result.Error);
    }

    /// <summary>Une partie a un seul débrief.</summary>
    [Fact]
    public async Task SaveAsync_ShouldRefuse_WhenAlreadySaved()
    {
        await _service.SaveAsync(new SaveDebriefRequestDto { MatchId = "EUW1_1", KeyPoint = "premier" }, CancellationToken.None);

        Result second = await _service.SaveAsync(new SaveDebriefRequestDto { MatchId = "EUW1_1", KeyPoint = "second" }, CancellationToken.None);

        Assert.Equal(DebriefErrors.AlreadySaved, second.Error);
    }
}
