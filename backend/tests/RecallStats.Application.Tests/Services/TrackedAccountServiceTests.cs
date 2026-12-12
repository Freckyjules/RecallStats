using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests des cas d'usage de <see cref="TrackedAccountService"/>.</summary>
public class TrackedAccountServiceTests
{
    private readonly FakeTrackedAccountRepository _repository;
    private readonly FakeRequestedPlayer _device;
    private readonly FakeRiotAccountClient _riot;
    private readonly FakeTimeProvider _time;
    private readonly TrackedAccountService _service;

    /// <summary>Prépare un service neuf : aucun compte suivi, Riot connaît Zephyr#EUW sur EUW.</summary>
    public TrackedAccountServiceTests()
    {
        _repository = new FakeTrackedAccountRepository();
        _device = new FakeRequestedPlayer();
        _riot = new FakeRiotAccountClient();
        _riot.AddPlayer("Zephyr", "EUW", "EUW");
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _service = new TrackedAccountService(_repository, _device, _riot, _time);
    }

    /// <summary>Un Riot ID existant sur le serveur rejoint les joueurs suivis.</summary>
    [Fact]
    public async Task TrackAsync_ShouldStoreAccount_WhenPlayerExists()
    {
        Result<TrackedAccountDto> result = await _service.TrackAsync(Request("Zephyr#EUW", "EUW"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        TrackedAccount account = Assert.Single(_repository.Accounts);
        Assert.Equal("Zephyr#EUW", account.RiotId);
        Assert.Equal(_time.GetUtcNow(), account.TrackedAt);
    }

    /// <summary>Le Riot ID retenu prend la casse officielle de Riot, pas celle de la saisie.</summary>
    [Fact]
    public async Task TrackAsync_ShouldUseRiotCasing_WhenRiotIdIsTypedInLowercase()
    {
        Result<TrackedAccountDto> result = await _service.TrackAsync(Request("zephyr#euw", "euw"), CancellationToken.None);

        Assert.Equal("Zephyr#EUW", result.Value.RiotId);
        Assert.Equal("EUW", result.Value.Region);
    }

    /// <summary>Un Riot ID mal formé est refusé comme un Riot ID inconnu, sans interroger Riot.</summary>
    /// <param name="riotId">Le Riot ID mal formé.</param>
    [Theory]
    [InlineData("Zephyr")]
    [InlineData("#EUW")]
    [InlineData("Zephyr#")]
    [InlineData("Ze#phyr#EUW")]
    [InlineData("   ")]
    public async Task TrackAsync_ShouldFailWithoutCallingRiot_WhenRiotIdIsMalformed(string riotId)
    {
        Result<TrackedAccountDto> result = await _service.TrackAsync(Request(riotId, "EUW"), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.PlayerNotFound, result.Error);
        Assert.Equal(0, _riot.CallCount);
    }

    /// <summary>Un Riot ID que Riot ne connaît pas sur ce serveur est refusé.</summary>
    [Fact]
    public async Task TrackAsync_ShouldFail_WhenPlayerIsUnknownOnRegion()
    {
        Result<TrackedAccountDto> result = await _service.TrackAsync(Request("Zephyr#EUW", "NA"), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.PlayerNotFound, result.Error);
    }

    /// <summary>Un serveur qui n'est pas proposé est refusé.</summary>
    [Fact]
    public async Task TrackAsync_ShouldFail_WhenRegionIsNotSupported()
    {
        Result<TrackedAccountDto> result = await _service.TrackAsync(Request("Zephyr#EUW", "MARS"), CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.UnknownRegion, result.Error);
    }

    /// <summary>Un nouveau compte valide s'ajoute aux joueurs suivis, sans retirer les autres.</summary>
    [Fact]
    public async Task TrackAsync_ShouldKeepPreviousTracked_WhenAnotherPlayerIsDeclared()
    {
        _repository.Accounts.Add(Account("Zephyr", "EUW", "EUW"));
        _riot.AddPlayer("Nova", "NA1", "NA");

        await _service.TrackAsync(Request("Nova#NA1", "NA"), CancellationToken.None);

        Assert.Equal(new[] { "Nova#NA1", "Zephyr#EUW" }, (await _service.GetAllAsync(CancellationToken.None)).Select(a => a.RiotId));
    }

    /// <summary>Un nouveau Riot ID refusé laisse le compte suivi en place.</summary>
    [Fact]
    public async Task TrackAsync_ShouldKeepPreviousAccount_WhenNewRiotIdIsRefused()
    {
        TrackedAccount previous = Account("Zephyr", "EUW", "EUW");
        _repository.Accounts.Add(previous);

        await _service.TrackAsync(Request("Inconnu#0000", "EUW"), CancellationToken.None);

        Assert.Same(previous, Assert.Single(_repository.Accounts));
    }

    /// <summary>Une panne de Riot remonte en exception, sans toucher au compte suivi.</summary>
    [Fact]
    public async Task TrackAsync_ShouldThrow_WhenRiotIsUnavailable()
    {
        _riot.IsUnavailable = true;

        await Assert.ThrowsAsync<ExternalServiceUnavailableException>(
            () => _service.TrackAsync(Request("Zephyr#EUW", "EUW"), CancellationToken.None));
        Assert.Empty(_repository.Accounts);
    }

    /// <summary>Sans compte déclaré, la lecture renvoie l'erreur dédiée.</summary>
    [Fact]
    public async Task GetAsync_ShouldFail_WhenNoAccountIsTracked()
    {
        Result<TrackedAccountDto> result = await _service.GetAsync(CancellationToken.None);

        Assert.Equal(TrackedAccountErrors.NoneTracked, result.Error);
    }

    /// <summary>Le compte affiché par l'appareil est renvoyé avec son Riot ID complet.</summary>
    [Fact]
    public async Task GetAsync_ShouldReturnAccount_WhenAccountIsTracked()
    {
        _device.Account = Account("Zephyr", "EUW", "EUW");

        Result<TrackedAccountDto> result = await _service.GetAsync(CancellationToken.None);

        Assert.Equal("Zephyr#EUW", result.Value.RiotId);
    }

    /// <summary>EUW est le seul serveur présélectionné, et vient en premier.</summary>
    [Fact]
    public void GetRegions_ShouldPreselectEuwOnly()
    {
        IReadOnlyList<RegionDto> regions = _service.GetRegions();

        Assert.Equal("EUW", regions[0].Code);
        Assert.Single(regions, r => r.IsDefault);
    }

    private static TrackAccountRequestDto Request(string riotId, string region)
    {
        return new TrackAccountRequestDto { RiotId = riotId, Region = region };
    }

    private static TrackedAccount Account(string gameName, string tagLine, string region)
    {
        return new TrackedAccount { Puuid = "puuid", GameName = gameName, TagLine = tagLine, Region = region };
    }
}
