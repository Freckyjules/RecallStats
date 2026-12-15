using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Dtos;
using RecallStats.Application.Services;
using RecallStats.Application.Tests.Fakes;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Services;

/// <summary>Tests de la lecture des parties des joueurs Master et plus par <see cref="MasterSweepService"/>.</summary>
public class MasterSweepServiceTests
{
    private readonly FakeTopPlayerRepository _players;
    private readonly FakeTopPlayerMatchRepository _matches;
    private readonly FakeRiotTopPlayerClient _riot;
    private readonly FakeRiotCallBudget _budget;
    private readonly FakeTimeProvider _time;
    private readonly MasterSweepService _service;

    /// <summary>Prépare un service neuf, sans joueur connu.</summary>
    public MasterSweepServiceTests()
    {
        _players = new FakeTopPlayerRepository();
        _matches = new FakeTopPlayerMatchRepository();
        _riot = new FakeRiotTopPlayerClient();
        _budget = new FakeRiotCallBudget();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero));
        _service = new MasterSweepService(new MasterSweeps(), _players, _matches, _riot, _budget, new FakePatchCatalog(), _time);
    }

    /// <summary>Une partie entre deux joueurs Master est gardée pour chacun d'eux, mais lue une seule fois.</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldReadMatchOnce_WhenTwoMastersPlayedIt()
    {
        AddPlayer("a", true, Match("1", "Ahri", "Zed"));
        AddPlayer("b", true, Match("1", "Zed", "Ahri"));

        await SweepAllAsync();

        Assert.Equal(new[] { "liste:a", "joueurs:1", "liste:b" }, _riot.Calls);
        Assert.Equal(new[] { "a", "b" }, _matches.Matches.Select(m => m.Puuid));
        Assert.All(_matches.Matches, m => Assert.True(m.IsMasterGame && !m.IsSpecialistGame));
    }

    /// <summary>Un joueur d'en face classé sous le Master n'est pas gardé, et ses parties ne sont pas lues.</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldIgnorePlayer_WhenBelowMaster()
    {
        AddPlayer("a", true, Match("1", "Ahri", "Zed"));
        AddPlayer("d", false, Match("1", "Zed", "Ahri"), Match("2", "Zed", "Garen"));

        await SweepAllAsync();

        Assert.Equal("a", Assert.Single(_matches.Matches).Puuid);
        Assert.DoesNotContain("liste:d", _riot.Calls);
    }

    /// <summary>La première partie d'un patch trop ancien arrête la lecture du joueur : les suivantes sont plus vieilles encore.</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldStop_WhenPatchIsTooOld()
    {
        AddPlayer("a", true, Match("1", "Ahri", "Zed"), Match("2", "Ahri", "Zed", "16.21"), Match("3", "Ahri", "Zed", "16.20"));

        await SweepAllAsync();

        Assert.Equal(new[] { "liste:a", "joueurs:1", "joueurs:2" }, _riot.Calls);
        Assert.Equal("1", Assert.Single(_matches.Matches).MatchId);
    }

    /// <summary>Un joueur lu en entier n'est relu que le lendemain, et seulement ses nouvelles parties.</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldReadOnlyNewMatches_TheNextDay()
    {
        AddPlayer("a", true, Match("1", "Ahri", "Zed"));
        await SweepAllAsync();
        Assert.NotNull(_players.Players[0].MatchesReadAt);
        _riot.Calls.Clear();
        _riot.Matches["a"].Insert(0, Match("2", "Ahri", "Garen"));

        bool hasWorked = await SweepAsync();
        _time.Advance(TimeSpan.FromDays(1) + TimeSpan.FromMinutes(1));
        await SweepAllAsync();

        Assert.False(hasWorked);
        Assert.Equal(new[] { "liste:a", "joueurs:2" }, _riot.Calls);
    }

    /// <summary>Une partie déjà lue par la recherche des spécialistes est seulement notée « Master + ».</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldMarkKnownMatch_WhenSpecialistAlreadyReadIt()
    {
        AddPlayer("a", true, Match("1", "Ahri", "Zed"));
        await _matches.AddAsync(new TopPlayerMatch { MatchId = "1", Puuid = "a", Region = "EUW", Patch = "16.24", IsSpecialistGame = true }, CancellationToken.None);

        await SweepAllAsync();

        TopPlayerMatch match = Assert.Single(_matches.Matches);
        Assert.True(match.IsSpecialistGame && match.IsMasterGame);
    }

    /// <summary>Tant que le classement n'a reconnu aucun Master, rien n'est lu ; dès qu'il en connaît, la lecture commence sans attendre.</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldWait_UntilMastersAreKnown()
    {
        AddPlayer("a", false, Match("1", "Ahri", "Zed"));

        bool before = await SweepAsync();
        _players.Players[0].IsMaster = true;
        await SweepAllAsync();

        Assert.False(before);
        Assert.Equal(new[] { "liste:a", "joueurs:1" }, _riot.Calls);
        Assert.Equal("a", Assert.Single(_matches.Matches).Puuid);
    }

    /// <summary>Sans appel disponible, rien n'est demandé à Riot.</summary>
    [Fact]
    public async Task SweepNextAsync_ShouldWait_WhenBudgetIsFull()
    {
        AddPlayer("a", true, Match("1", "Ahri", "Zed"));
        _budget.CanSearch = false;

        bool hasWorked = await SweepAsync();

        Assert.False(hasWorked);
        Assert.Empty(_riot.Calls);
    }

    private static RiotMatchDto Match(string id, string champion, string opponent, string patch = "16.24")
    {
        return new RiotMatchDto { MatchId = id, Queue = MatchQueue.SoloDuo, Role = LaneRole.Mid, ChampionName = champion, OpponentChampionName = opponent, Patch = patch };
    }

    private void AddPlayer(string puuid, bool isMaster, params RiotMatchDto[] matches)
    {
        _players.Players.Add(new TopPlayer { Id = _players.Players.Count + 1, Puuid = puuid, Region = "EUW", IsMaster = isMaster });
        _riot.Matches[puuid] = matches.ToList();
    }

    private async Task<bool> SweepAsync() => await _service.SweepNextAsync("EUW", CancellationToken.None);

    private async Task SweepAllAsync()
    {
        while (await SweepAsync())
        {
        }
    }
}
