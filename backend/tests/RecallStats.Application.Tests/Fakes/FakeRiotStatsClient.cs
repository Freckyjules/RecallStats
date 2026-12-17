using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Faux Riot pour le classement et les parties d'un joueur.</summary>
public class FakeRiotStatsClient : IRiotStatsClient
{
    private readonly List<RiotLeagueEntryDto> _entries;
    private readonly List<RiotMatchDto> _matches;
    private bool _isUnavailable;
    private string? _unavailablePuuid;
    private int _matchReadCount;
    private int _itemsReadCount;

    /// <summary>Classement du moment, une entrée par file classée.</summary>
    public List<RiotLeagueEntryDto> Entries
    {
        get { return _entries; }
    }

    /// <summary>Parties connues de Riot.</summary>
    public List<RiotMatchDto> Matches
    {
        get { return _matches; }
    }

    /// <summary>Simule une panne de Riot.</summary>
    public bool IsUnavailable
    {
        get { return _isUnavailable; }
        set { _isUnavailable = value; }
    }

    /// <summary>Simule une erreur de Riot pour un seul joueur ; <c>null</c> pour aucun.</summary>
    public string? UnavailablePuuid
    {
        get { return _unavailablePuuid; }
        set { _unavailablePuuid = value; }
    }

    /// <summary>Nombre de parties lues une à une, l'appel coûteux.</summary>
    public int MatchReadCount
    {
        get { return _matchReadCount; }
    }

    /// <summary>Initialise un Riot sans classement ni partie.</summary>
    public FakeRiotStatsClient()
    {
        _entries = new List<RiotLeagueEntryDto>();
        _matches = new List<RiotMatchDto>();
        _isUnavailable = false;
        _unavailablePuuid = null;
        _matchReadCount = 0;
        _itemsReadCount = 0;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotLeagueEntryDto>> GetLeagueEntriesAsync(string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable(puuid);
        IReadOnlyList<RiotLeagueEntryDto> result = _entries.ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, MatchQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        ThrowIfUnavailable(puuid);
        IReadOnlyList<string> result = _matches
            .Where(m => m.Queue == queue && m.GameEndAt >= from && m.GameEndAt < to)
            .OrderByDescending(m => m.GameEndAt)
            .Select(m => m.MatchId)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<RiotMatchDto?> GetMatchAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable(puuid);
        _matchReadCount++;
        return Task.FromResult(_matches.FirstOrDefault(m => m.MatchId == matchId));
    }

    /// <summary>Nombre de chronologies lues.</summary>
    public int ItemsReadCount
    {
        get { return _itemsReadCount; }
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotItemEventDto>> GetItemEventsAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable(puuid);
        _itemsReadCount++;
        IReadOnlyList<RiotItemEventDto> events = new List<RiotItemEventDto> { new RiotItemEventDto { ItemId = 3118 } };
        return Task.FromResult(events);
    }

    /// <inheritdoc />
    public Task<LaneDuelDto?> GetLaneDuelAsync(string matchId, string puuid, string opponentChampionName, string region, CancellationToken ct)
    {
        ThrowIfUnavailable(puuid);
        return Task.FromResult<LaneDuelDto?>(null);
    }

    private void ThrowIfUnavailable(string puuid)
    {
        if (_isUnavailable || puuid == _unavailablePuuid)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }
    }
}
