using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.LiveGame;
using RecallStats.Application.MatchupNotes;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests des notes de matchup de <see cref="MatchupNoteService"/>.</summary>
public class MatchupNoteServiceTests
{
    private readonly FakeRequestedPlayer _accounts;
    private readonly FakeMatchupNoteRepository _notes;
    private readonly FakePlayedMatchRepository _matches;
    private readonly MatchupNoteService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est suivi et a perdu une partie Ahri contre Zed en Mid.</summary>
    public MatchupNoteServiceTests()
    {
        _accounts = new FakeRequestedPlayer();
        _accounts.Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW" };
        _notes = new FakeMatchupNoteRepository();
        _matches = new FakePlayedMatchRepository();
        _matches.Matches.Add(new PlayedMatch
        {
            MatchId = "EUW1_1",
            Puuid = "puuid",
            Role = LaneRole.Mid,
            ChampionName = "Ahri",
            OpponentChampionName = "Zed",
            GameEndAt = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero)
        });
        FakeTimeProvider time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 20, 0, 0, TimeSpan.Zero));
        _service = new MatchupNoteService(_accounts, _notes, _matches, new FakeGameDebriefRepository(), new FakeChampionCatalog(), new LiveGameTracker(), time);
    }

    /// <summary>La note est datée de la partie, porte son résultat et son matchup.</summary>
    [Fact]
    public async Task AddForMatchAsync_ShouldStoreNoteWithGameDateAndResult()
    {
        Result<MatchupNoteDto> result = await AddAsync("  Garder le flash  ");

        Assert.Equal("11/12/2026 · Défaite", result.Value.Heading);
        Assert.Equal("Garder le flash", result.Value.Text);
        Assert.Equal("Zed", Assert.Single(_notes.Notes).OpponentId);
    }

    /// <summary>L'adversaire corrigé à la main pendant la partie l'emporte sur celui de Riot.</summary>
    [Fact]
    public async Task AddForMatchAsync_ShouldUseCorrectedOpponent_WhenGiven()
    {
        await _service.AddForMatchAsync(new AddMatchNoteRequestDto { MatchId = "EUW1_1", Text = "note", OpponentId = "Garen" }, CancellationToken.None);

        Assert.Equal("Garen", _notes.Notes[0].OpponentId);
    }

    /// <summary>Une note vide, une partie inconnue et une seconde note sur la même partie sont refusées.</summary>
    [Fact]
    public async Task AddForMatchAsync_ShouldRefuse_WhenEmptyUnknownOrAlreadyWritten()
    {
        Result<MatchupNoteDto> empty = await AddAsync("   ");
        Result<MatchupNoteDto> unknown = await _service.AddForMatchAsync(new AddMatchNoteRequestDto { MatchId = "EUW1_404", Text = "note" }, CancellationToken.None);
        await AddAsync("première");
        Result<MatchupNoteDto> second = await AddAsync("seconde");

        Assert.Equal(MatchupNoteErrors.Empty, empty.Error);
        Assert.Equal(MatchupNoteErrors.MatchNotFound, unknown.Error);
        Assert.Equal(MatchupNoteErrors.AlreadyWritten, second.Error);
        Assert.Single(_notes.Notes);
    }

    /// <summary>Un texte trop long est coupé à 500 caractères.</summary>
    [Fact]
    public async Task AddForMatchAsync_ShouldCutText_WhenLongerThanLimit()
    {
        Result<MatchupNoteDto> result = await AddAsync(new string('a', 510));

        Assert.Equal(500, result.Value.Text.Length);
    }

    /// <summary>Une note libre est datée du jour, sans partie, et un matchup peut en avoir plusieurs.</summary>
    [Fact]
    public async Task AddFreeAsync_ShouldDateNoteToday_AndAllowSeveral()
    {
        AddFreeNoteRequestDto request = new AddFreeNoteRequestDto { ChampionId = "Ahri", OpponentId = "Ahri", Role = LaneRole.Mid, Text = "miroir" };

        Result<MatchupNoteDto> first = await _service.AddFreeAsync(request, CancellationToken.None);
        Result<MatchupNoteDto> second = await _service.AddFreeAsync(request, CancellationToken.None);

        Assert.Equal("12/12/2026 · Note libre", first.Value.Heading);
        Assert.True(second.IsSuccess);
    }

    /// <summary>Une note libre vide ou sur un champion inexistant est refusée.</summary>
    [Fact]
    public async Task AddFreeAsync_ShouldRefuse_WhenEmptyOrChampionIsUnknown()
    {
        Result<MatchupNoteDto> empty = await _service.AddFreeAsync(new AddFreeNoteRequestDto { ChampionId = "Ahri", OpponentId = "Zed", Text = " " }, CancellationToken.None);
        Result<MatchupNoteDto> unknown = await _service.AddFreeAsync(new AddFreeNoteRequestDto { ChampionId = "Ahri", OpponentId = "Personne", Text = "note" }, CancellationToken.None);

        Assert.Equal(MatchupNoteErrors.Empty, empty.Error);
        Assert.Equal(MatchupNoteErrors.UnknownChampion, unknown.Error);
    }

    /// <summary>Vider une note en la modifiant la laisse intacte.</summary>
    [Fact]
    public async Task EditAsync_ShouldKeepNote_WhenNewTextIsEmpty()
    {
        int id = (await AddAsync("texte")).Value.Id;

        Result<MatchupNoteDto> result = await _service.EditAsync(id, new EditNoteRequestDto { Text = " " }, CancellationToken.None);

        Assert.Equal(MatchupNoteErrors.Empty, result.Error);
        Assert.Equal("texte", _notes.Notes[0].Text);
    }

    /// <summary>Rien n'est supprimé tant que le joueur n'a pas confirmé.</summary>
    [Fact]
    public async Task DeleteAsync_ShouldAskConfirmation_BeforeDeleting()
    {
        int id = (await AddAsync("texte")).Value.Id;

        Result asked = await _service.DeleteAsync(id, false, CancellationToken.None);
        int countAfterAsking = _notes.Notes.Count;
        Result confirmed = await _service.DeleteAsync(id, true, CancellationToken.None);

        Assert.Equal(MatchupNoteErrors.ConfirmationRequired, asked.Error);
        Assert.Equal(1, countAfterAsking);
        Assert.True(confirmed.IsSuccess);
        Assert.Empty(_notes.Notes);
    }

    /// <summary>Un compte ne peut ni voir ni toucher les notes d'un autre.</summary>
    [Fact]
    public async Task EditAsync_ShouldFail_WhenNoteBelongsToAnotherAccount()
    {
        int id = (await AddAsync("texte")).Value.Id;
        _accounts.Account = new TrackedAccount { Puuid = "autre", GameName = "Nova", TagLine = "EUW", Region = "EUW" };

        Result<MatchupNoteDto> result = await _service.EditAsync(id, new EditNoteRequestDto { Text = "volé" }, CancellationToken.None);

        Assert.Equal(MatchupNoteErrors.NotFound, result.Error);
    }

    /// <summary>Les dernières parties portent leur note.</summary>
    [Fact]
    public async Task GetRecentGamesAsync_ShouldAttachNoteToItsGame()
    {
        await AddAsync("texte");

        Result<IReadOnlyList<RecentGameDto>> result = await _service.GetRecentGamesAsync(CancellationToken.None);

        RecentGameDto game = Assert.Single(result.Value);
        Assert.Equal("texte", game.Note?.Text);
        Assert.Equal("Mid", game.RoleLabel);
    }

    private Task<Result<MatchupNoteDto>> AddAsync(string text)
    {
        return _service.AddForMatchAsync(new AddMatchNoteRequestDto { MatchId = "EUW1_1", Text = text }, CancellationToken.None);
    }
}
