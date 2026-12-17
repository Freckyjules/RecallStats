using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Enums;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux Riot des meilleurs joueurs : leur rang, leurs champions de prédilection et leurs parties.</summary>
public class FakeTopPlayers : IRiotTopPlayerClient
{
    private static readonly string[] _topTiers = new[] { "MASTER", "GRANDMASTER", "CHALLENGER" };

    private readonly List<(string Puuid, string Region, (string Tier, string Division) Rank, List<int> ChampionKeys)> _players;
    private readonly List<(string Puuid, RiotMatchDto Match, List<RiotItemEventDto> Events)> _games;
    private bool _isUnavailable;

    /// <summary>Simule une panne de Riot : tout appel lève une exception.</summary>
    public bool IsUnavailable
    {
        get { return _isUnavailable; }
        set { _isUnavailable = value; }
    }

    /// <summary>Initialise un classement vide.</summary>
    public FakeTopPlayers()
    {
        _players = new List<(string Puuid, string Region, (string Tier, string Division) Rank, List<int> ChampionKeys)>();
        _games = new List<(string Puuid, RiotMatchDto Match, List<RiotItemEventDto> Events)>();
        _isUnavailable = false;
    }

    /// <summary>Déclare un joueur classé en Solo/Duo.</summary>
    /// <param name="region">Son serveur.</param>
    /// <param name="rank">Son rang, écrit comme à l'écran.</param>
    /// <param name="championIds">Ses champions les plus joués.</param>
    /// <returns>L'identifiant du joueur.</returns>
    public string AddPlayer(string region, string rank, params string[] championIds)
    {
        string puuid = $"top-{_players.Count + 1}";
        _players.Add((puuid, region, RankParser.Rank(rank), championIds.Select(FakeChampionCatalog.KeyOf).ToList()));
        return puuid;
    }

    /// <summary>Joue une partie.</summary>
    /// <param name="puuid">Le joueur.</param>
    /// <param name="game">La partie et ses achats.</param>
    /// <param name="patch">Le patch.</param>
    /// <param name="gameEndAt">Fin de la partie.</param>
    public void Play(string puuid, ItemGame game, string patch, DateTimeOffset gameEndAt) => Play(puuid, game, patch, gameEndAt, $"TOP_{_games.Count + 1}");

    /// <summary>Ajoute une partie jouée par un joueur, sous un identifiant donné : deux joueurs de la même partie le partagent.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="game">La partie, avec ses achats.</param>
    /// <param name="patch">Le patch de la partie.</param>
    /// <param name="gameEndAt">La fin de la partie.</param>
    /// <param name="matchId">L'identifiant Riot de la partie.</param>
    public void Play(string puuid, ItemGame game, string patch, DateTimeOffset gameEndAt, string matchId)
    {
        RiotMatchDto match = new RiotMatchDto
        {
            MatchId = matchId,
            Queue = game.Queue,
            GameEndAt = gameEndAt,
            Win = game.Win,
            Role = game.Role,
            ChampionName = game.Champion,
            OpponentChampionName = game.Opponent,
            Patch = patch
        };
        _games.Add((puuid, match, game.Events));
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotTopPlayerDto>> GetTopPlayersAsync(string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        IReadOnlyList<RiotTopPlayerDto> players = _players
            .Where(p => p.Region == region && _topTiers.Contains(p.Rank.Tier))
            .Select(p => new RiotTopPlayerDto { Puuid = p.Puuid, LeaguePoints = 500, IsMaster = true })
            .ToList();
        return Task.FromResult(players);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotTopPlayerDto>> GetDiamondPlayersAsync(string region, int page, CancellationToken ct)
    {
        ThrowIfUnavailable();
        IReadOnlyList<RiotTopPlayerDto> players = _players
            .Where(p => page == 1 && p.Region == region && p.Rank == ("DIAMOND", "I"))
            .Select(p => new RiotTopPlayerDto { Puuid = p.Puuid, LeaguePoints = 50 })
            .ToList();
        return Task.FromResult(players);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotChampionMasteryDto>> GetMostPlayedChampionsAsync(string puuid, string region, int count, CancellationToken ct)
    {
        ThrowIfUnavailable();
        IReadOnlyList<RiotChampionMasteryDto> champions = _players
            .Single(p => p.Puuid == puuid).ChampionKeys
            .Take(count)
            .Select(key => new RiotChampionMasteryDto { ChampionKey = key, LastPlayedAt = DateTimeOffset.MaxValue })
            .ToList();
        return Task.FromResult(champions);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, MatchQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        ThrowIfUnavailable();
        IReadOnlyList<string> ids = _games
            .Where(g => g.Puuid == puuid && g.Match.Queue == queue && g.Match.GameEndAt >= from && g.Match.GameEndAt < to)
            .OrderByDescending(g => g.Match.GameEndAt)
            .Select(g => g.Match.MatchId)
            .ToList();
        return Task.FromResult(ids);
    }

    /// <inheritdoc />
    public Task<RiotMatchDto?> GetMatchAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        return Task.FromResult<RiotMatchDto?>(_games.Single(g => g.Match.MatchId == matchId && g.Puuid == puuid).Match);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotItemEventDto>> GetItemEventsAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        return Task.FromResult<IReadOnlyList<RiotItemEventDto>>(_games.Single(g => g.Match.MatchId == matchId && g.Puuid == puuid).Events);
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
        ThrowIfUnavailable();
        IReadOnlyList<RiotMatchPlayerDto> players = _games
            .Where(g => g.Match.MatchId == matchId)
            .Select(g => new RiotMatchPlayerDto
            {
                Puuid = g.Puuid,
                Queue = g.Match.Queue,
                Patch = g.Match.Patch,
                Win = g.Match.Win,
                Role = g.Match.Role,
                ChampionName = g.Match.ChampionName,
                OpponentChampionName = g.Match.OpponentChampionName
            })
            .ToList();
        return Task.FromResult(players);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotLeagueEntryDto>> GetLeagueEntriesAsync(string puuid, string region, CancellationToken ct) => throw new NotSupportedException();

    private void ThrowIfUnavailable()
    {
        if (_isUnavailable)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }
    }
}
