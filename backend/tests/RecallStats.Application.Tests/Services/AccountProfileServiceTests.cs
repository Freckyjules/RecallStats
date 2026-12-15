using Microsoft.Extensions.Logging.Abstractions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests du profil de la carte du compte suivi, rassemblé par <see cref="AccountProfileService"/>.</summary>
public class AccountProfileServiceTests
{
    private static readonly DateTimeOffset _trackedAt = new DateTimeOffset(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeRequestedPlayer _device;
    private readonly FakeRiotAccountClient _riot;
    private readonly FakePlayedMatchRepository _matches;
    private readonly FakeMatchupNoteRepository _notes;
    private readonly AccountProfileService _service;

    /// <summary>Prépare un service neuf : Zephyr#EUW est affiché, suivi depuis le 2 décembre, sans partie ni note.</summary>
    public AccountProfileServiceTests()
    {
        _device = new FakeRequestedPlayer
        {
            Account = new TrackedAccount { Puuid = "puuid", GameName = "Zephyr", TagLine = "EUW", Region = "EUW", TrackedAt = _trackedAt }
        };
        _riot = new FakeRiotAccountClient();
        _matches = new FakePlayedMatchRepository();
        _notes = new FakeMatchupNoteRepository();
        _service = new AccountProfileService(
            _device, _riot, new FakeProfileIconCatalog(), _matches, _notes, new FakeChampionCatalog(), NullLogger<AccountProfileService>.Instance);
    }

    /// <summary>Sans compte annoncé par l'appareil, le profil est refusé.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenNoAccountIsTracked()
    {
        _device.Account = null;

        Result<AccountProfileDto> result = await _service.GetAsync(CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    /// <summary>L'icône et le niveau viennent de Riot.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnIconAndLevel_WhenRiotKnowsThePlayer()
    {
        _riot.SetSummoner("puuid", 4568, 412);

        AccountProfileDto profile = (await _service.GetAsync(CancellationToken.None)).Value;

        Assert.Equal(FakeProfileIconCatalog.UrlOf(4568), profile.ProfileIconUrl);
        Assert.Equal(412, profile.SummonerLevel);
    }

    /// <summary>Une panne de Riot n'empêche pas d'afficher la carte, simplement sans icône ni niveau.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnProfileWithoutIcon_WhenRiotIsUnavailable()
    {
        _riot.IsUnavailable = true;
        Play("Ahri", 2);

        Result<AccountProfileDto> result = await _service.GetAsync(CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(string.Empty, result.Value.ProfileIconUrl);
        Assert.Null(result.Value.SummonerLevel);
        Assert.Equal(2, result.Value.GamesCount);
    }

    /// <summary>Le bandeau prend le champion le plus joué ; les remakes ne comptent pas.</summary>
    [Fact]
    public async Task GetAsync_ShouldPutMostPlayedChampionInBanner_WhenRemakesAreIgnored()
    {
        Play("Ahri", 2);
        Play("Garen", 3, isRemake: true);
        Play("Zed", 1);

        AccountProfileDto profile = (await _service.GetAsync(CancellationToken.None)).Value;

        Assert.Equal("Ahri", profile.BannerChampion?.Id);
    }

    /// <summary>Sans partie enregistrée, le bandeau reste uni.</summary>
    [Fact]
    public async Task GetAsync_ShouldLeaveBannerEmpty_WhenNoGameIsRecorded()
    {
        AccountProfileDto profile = (await _service.GetAsync(CancellationToken.None)).Value;

        Assert.Null(profile.BannerChampion);
    }

    /// <summary>L'historique compte les parties hors remakes et les notes du seul compte affiché.</summary>
    [Fact]
    public async Task GetAsync_ShouldCountGamesAndNotes_OfDisplayedAccountOnly()
    {
        Play("Ahri", 3);
        Play("Ahri", 1, isRemake: true);
        Play("Ahri", 2, puuid: "autre");
        _notes.Notes.Add(new MatchupNote { Puuid = "puuid", ChampionId = "Ahri", OpponentId = "Zed", Role = LaneRole.Mid, Text = "note" });
        _notes.Notes.Add(new MatchupNote { Puuid = "autre", ChampionId = "Ahri", OpponentId = "Zed", Role = LaneRole.Mid, Text = "note" });

        AccountProfileDto profile = (await _service.GetAsync(CancellationToken.None)).Value;

        Assert.Equal(_trackedAt, profile.TrackedSince);
        Assert.Equal(3, profile.GamesCount);
        Assert.Equal(1, profile.NotesCount);
    }

    private void Play(string champion, int games, bool isRemake = false, string puuid = "puuid")
    {
        for (int i = 0; i < games; i++)
        {
            _matches.Matches.Add(new PlayedMatch
            {
                MatchId = $"EUW1_{_matches.Matches.Count}",
                Puuid = puuid,
                Role = LaneRole.Mid,
                IsRemake = isRemake,
                ChampionName = champion,
                OpponentChampionName = "Zed"
            });
        }
    }
}
