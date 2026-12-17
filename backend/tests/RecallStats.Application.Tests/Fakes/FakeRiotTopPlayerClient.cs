using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Faux Riot des meilleurs joueurs, qui retient ce qu'on lui demande.</summary>
public class FakeRiotTopPlayerClient : IRiotTopPlayerClient
{
    private readonly Dictionary<string, List<RiotChampionMasteryDto>> _champions;
    private readonly Dictionary<string, List<RiotMatchDto>> _matches;
    private readonly List<string> _calls;
    private readonly List<string[]> _diamondPages;
    private string? _failingCall;

    /// <summary>Champions de chaque joueur, dans l'ordre du classement.</summary>
    public Dictionary<string, List<RiotChampionMasteryDto>> Champions
    {
        get { return _champions; }
    }

    /// <summary>Parties de chaque joueur, de la plus récente à la plus ancienne.</summary>
    public Dictionary<string, List<RiotMatchDto>> Matches
    {
        get { return _matches; }
    }

    /// <summary>Joueurs Diamant I, page par page.</summary>
    public List<string[]> DiamondPages
    {
        get { return _diamondPages; }
    }

    /// <summary>Demandes reçues, dans l'ordre : « classement », « diamant:page », « champions:joueur », « liste:joueur », « partie:id », « joueurs:id » ou « objets:id ».</summary>
    public List<string> Calls
    {
        get { return _calls; }
    }

    /// <summary>Demande à laquelle Riot ne répond pas ; <c>null</c> pour aucune.</summary>
    public string? FailingCall
    {
        get { return _failingCall; }
        set { _failingCall = value; }
    }

    /// <summary>Initialise un Riot sans joueur.</summary>
    public FakeRiotTopPlayerClient()
    {
        _champions = new Dictionary<string, List<RiotChampionMasteryDto>>();
        _matches = new Dictionary<string, List<RiotMatchDto>>();
        _calls = new List<string>();
        _diamondPages = new List<string[]>();
        _failingCall = null;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotTopPlayerDto>> GetTopPlayersAsync(string region, CancellationToken ct)
    {
        Record("classement");
        return Task.FromResult<IReadOnlyList<RiotTopPlayerDto>>(_champions.Keys.Select(puuid => new RiotTopPlayerDto { Puuid = puuid }).ToList());
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotTopPlayerDto>> GetDiamondPlayersAsync(string region, int page, CancellationToken ct)
    {
        Record($"diamant:{page}");
        string[] puuids = _diamondPages.ElementAtOrDefault(page - 1) ?? Array.Empty<string>();
        return Task.FromResult<IReadOnlyList<RiotTopPlayerDto>>(puuids.Select(puuid => new RiotTopPlayerDto { Puuid = puuid }).ToList());
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotChampionMasteryDto>> GetMostPlayedChampionsAsync(string puuid, string region, int count, CancellationToken ct)
    {
        Record($"champions:{puuid}");
        return Task.FromResult<IReadOnlyList<RiotChampionMasteryDto>>(_champions[puuid].Take(count).ToList());
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, MatchQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        Record($"liste:{puuid}");
        return Task.FromResult<IReadOnlyList<string>>(_matches[puuid].Select(m => m.MatchId).ToList());
    }

    /// <inheritdoc />
    public Task<RiotMatchDto?> GetMatchAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        Record($"partie:{matchId}");
        return Task.FromResult(_matches[puuid].Find(m => m.MatchId == matchId));
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotItemEventDto>> GetItemEventsAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        Record($"objets:{matchId}");
        return Task.FromResult<IReadOnlyList<RiotItemEventDto>>(new List<RiotItemEventDto> { new RiotItemEventDto { ItemId = 3118 } });
    }

    /// <inheritdoc />
    public Task<LaneDuelDto?> GetLaneDuelAsync(string matchId, string puuid, string opponentChampionName, string region, CancellationToken ct)
    {
        // Les meilleurs joueurs ne servent qu'aux objets : leur duel de lane n'est jamais lu.
        return Task.FromResult<LaneDuelDto?>(null);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotMatchPlayerDto>> GetMatchPlayersAsync(string matchId, string region, CancellationToken ct)
    {
        Record($"joueurs:{matchId}");
        IReadOnlyList<RiotMatchPlayerDto> players = _matches
            .SelectMany(p => p.Value.Where(m => m.MatchId == matchId).Select(m => new RiotMatchPlayerDto
            {
                Puuid = p.Key,
                Queue = m.Queue,
                Patch = m.Patch,
                Win = m.Win,
                Role = m.Role,
                ChampionName = m.ChampionName,
                OpponentChampionName = m.OpponentChampionName
            }))
            .ToList();
        return Task.FromResult(players);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotLeagueEntryDto>> GetLeagueEntriesAsync(string puuid, string region, CancellationToken ct) => throw new NotSupportedException();

    private void Record(string call)
    {
        _calls.Add(call);
        if (call == _failingCall)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }
    }
}
