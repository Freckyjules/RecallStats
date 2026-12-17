using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux Riot des scénarios : comptes, classement et parties du compte suivi, déclarés par les étapes.</summary>
public class FakeRiot : IRiotAccountClient, IRiotStatsClient
{
    private readonly Dictionary<string, RiotAccountDto> _players;
    private readonly Dictionary<string, RiotSummonerDto> _summoners;
    private readonly Dictionary<RankedQueue, RiotLeagueEntryDto> _entries;
    private readonly List<RiotMatchDto> _matches;
    private readonly HashSet<string> _refusedPuuids;
    private readonly Dictionary<string, List<RiotItemEventDto>> _itemEvents;
    private bool _isUnavailable;
    private LaneDuelDto? _laneDuel;
    private readonly Dictionary<string, LaneDuelDto> _laneDuels;
    private MatchDetails? _nextDetails;

    /// <summary>Simule une panne de Riot : tout appel lève une exception.</summary>
    public bool IsUnavailable
    {
        get { return _isUnavailable; }
        set { _isUnavailable = value; }
    }

    /// <summary>Déroulé du duel de lane publié pour chaque partie ; <c>null</c> tant qu'aucun scénario n'en donne.</summary>
    public LaneDuelDto? LaneDuel
    {
        get { return _laneDuel; }
        set { _laneDuel = value; }
    }

    /// <summary>Publie le duel de lane d'une partie précise, à la place du duel commun.</summary>
    /// <param name="matchId">La partie.</param>
    /// <param name="duel">Son duel.</param>
    public void SetLaneDuel(string matchId, LaneDuelDto duel) => _laneDuels[matchId] = duel;

    /// <summary>Détail donné à la prochaine partie publiée.</summary>
    public MatchDetails? NextDetails
    {
        get { return _nextDetails; }
        set { _nextDetails = value; }
    }

    /// <summary>Initialise un Riot sans joueur, sans classement ni partie.</summary>
    public FakeRiot()
    {
        _laneDuels = new Dictionary<string, LaneDuelDto>();
        _players = new Dictionary<string, RiotAccountDto>(StringComparer.OrdinalIgnoreCase);
        _summoners = new Dictionary<string, RiotSummonerDto>(StringComparer.OrdinalIgnoreCase);
        _entries = new Dictionary<RankedQueue, RiotLeagueEntryDto>();
        _matches = new List<RiotMatchDto>();
        _refusedPuuids = new HashSet<string>();
        _itemEvents = new Dictionary<string, List<RiotItemEventDto>>();
        _isUnavailable = false;
    }

    /// <summary>Déclare un joueur qui a déjà joué sur un serveur.</summary>
    /// <param name="riotId">Riot ID avec sa casse officielle, au format <c>Nom#TAG</c>.</param>
    /// <param name="region">Code du serveur.</param>
    public void AddPlayer(string riotId, string region)
    {
        string[] parts = riotId.Split('#');
        RiotAccountDto account = new RiotAccountDto { Puuid = $"puuid-{riotId}", GameName = parts[0], TagLine = parts[1] };
        _players[PlayerKey(riotId, region)] = account;
    }

    /// <summary>Retire un joueur d'un serveur, s'il y était.</summary>
    /// <param name="riotId">Riot ID au format <c>Nom#TAG</c>.</param>
    /// <param name="region">Code du serveur.</param>
    public void RemovePlayer(string riotId, string region) => _players.Remove(PlayerKey(riotId, region));

    /// <summary>Change l'identifiant d'un joueur et refuse l'ancien, comme Riot après un changement de clé.</summary>
    /// <param name="riotId">Le Riot ID.</param>
    /// <param name="region">Le serveur.</param>
    public void RenewPuuid(string riotId, string region)
    {
        RiotAccountDto account = _players[PlayerKey(riotId, region)];
        _refusedPuuids.Add(account.Puuid);
        account.Puuid = $"{account.Puuid}-nouveau";
    }

    /// <summary>Place le compte suivi à un rang dans une file, sans changer son bilan.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="tier">Palier au format Riot.</param>
    /// <param name="division">Division au format Riot.</param>
    /// <param name="leaguePoints">LP.</param>
    public void SetRank(RankedQueue queue, string tier, string division, int leaguePoints)
    {
        RiotLeagueEntryDto entry = GetOrCreateEntry(queue);
        entry.Tier = tier;
        entry.Division = division;
        entry.LeaguePoints = leaguePoints;
    }

    /// <summary>Fixe le bilan de la saison dans une file.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="wins">Victoires.</param>
    /// <param name="losses">Défaites.</param>
    public void SetSeasonRecord(RankedQueue queue, int wins, int losses)
    {
        RiotLeagueEntryDto entry = GetOrCreateEntry(queue);
        entry.Wins = wins;
        entry.Losses = losses;
    }

    /// <summary>Retire tout classement dans une file.</summary>
    /// <param name="queue">La file.</param>
    public void RemoveRank(RankedQueue queue) => _entries.Remove(queue);

    /// <summary>Indique si le compte suivi a déjà un classement dans une file.</summary>
    /// <param name="queue">La file.</param>
    /// <returns><c>true</c> s'il est classé.</returns>
    public bool HasRank(RankedQueue queue) => _entries.ContainsKey(queue);

    /// <summary>Ajoute une partie terminée, sans toucher au bilan de la saison.</summary>
    /// <param name="queue">Type de partie.</param>
    /// <param name="gameEndAt">Fin de la partie.</param>
    /// <param name="win">Résultat.</param>
    /// <param name="championName">Champion joué.</param>
    /// <param name="opponentName">Champion ennemi du même rôle.</param>
    /// <param name="role">Rôle réellement joué.</param>
    /// <param name="isRemake">Partie annulée en remake.</param>
    /// <returns>L'identifiant de la partie.</returns>
    public string AddMatch(
        MatchQueue queue,
        DateTimeOffset gameEndAt,
        bool win,
        string championName = "Ahri",
        string opponentName = "Zed",
        LaneRole role = LaneRole.Mid,
        bool isRemake = false)
    {
        string matchId = $"EUW1_{_matches.Count + 1}";
        _matches.Add(new RiotMatchDto
        {
            MatchId = matchId,
            Queue = queue,
            GameEndAt = gameEndAt,
            Win = win,
            IsRemake = isRemake,
            Role = role,
            ChampionName = championName,
            OpponentChampionName = opponentName,
            Details = _nextDetails
        });
        _nextDetails = null;
        return matchId;
    }

    /// <summary>Joue une partie classée : le bilan de la saison et la liste des parties sont mis à jour.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="gameEndAt">Fin de la partie.</param>
    /// <param name="win">Résultat.</param>
    /// <param name="championName">Champion joué.</param>
    /// <param name="opponentName">Champion ennemi du même rôle.</param>
    /// <param name="role">Rôle réellement joué.</param>
    /// <returns>L'identifiant de la partie.</returns>
    public string PlayGame(RankedQueue queue, DateTimeOffset gameEndAt, bool win, string championName, string opponentName = "Zed", LaneRole role = LaneRole.Mid)
    {
        RiotLeagueEntryDto entry = GetOrCreateEntry(queue);
        entry.Wins += win ? 1 : 0;
        entry.Losses += win ? 0 : 1;
        return AddMatch(queue == RankedQueue.SoloDuo ? MatchQueue.SoloDuo : MatchQueue.Flex, gameEndAt, win, championName, opponentName, role);
    }

    /// <inheritdoc />
    public Task<RiotAccountDto?> FindLeagueAccountAsync(string gameName, string tagLine, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        _players.TryGetValue(PlayerKey($"{gameName}#{tagLine}", region), out RiotAccountDto? account);
        return Task.FromResult(account);
    }

    /// <summary>Donne à un joueur une icône de profil et un niveau ; sans appel, il a l'icône 0 et le niveau 1.</summary>
    /// <param name="riotId">Riot ID au format <c>Nom#TAG</c>.</param>
    /// <param name="profileIconId">Numéro de l'icône.</param>
    /// <param name="summonerLevel">Niveau du compte.</param>
    public void SetSummoner(string riotId, int profileIconId, int summonerLevel)
    {
        _summoners[riotId] = new RiotSummonerDto { ProfileIconId = profileIconId, SummonerLevel = summonerLevel };
    }

    /// <inheritdoc />
    public Task<RiotSummonerDto?> GetSummonerAsync(string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        RiotAccountDto? account = _players.Values.FirstOrDefault(p => p.Puuid == puuid);
        if (account is null)
        {
            return Task.FromResult<RiotSummonerDto?>(null);
        }

        RiotSummonerDto summoner = _summoners.GetValueOrDefault($"{account.GameName}#{account.TagLine}") ?? new RiotSummonerDto { ProfileIconId = 0, SummonerLevel = 1 };
        return Task.FromResult<RiotSummonerDto?>(summoner);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotLeagueEntryDto>> GetLeagueEntriesAsync(string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        if (_refusedPuuids.Contains(puuid))
        {
            throw new ExternalServiceUnavailableException("Riot", "Identifiant chiffré avec une autre clé.");
        }

        IReadOnlyList<RiotLeagueEntryDto> entries = _entries.Values.ToList();
        return Task.FromResult(entries);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, MatchQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        ThrowIfUnavailable();
        IReadOnlyList<string> ids = _matches
            .Where(m => m.Queue == queue && m.GameEndAt >= from && m.GameEndAt < to)
            .OrderByDescending(m => m.GameEndAt)
            .Select(m => m.MatchId)
            .ToList();
        return Task.FromResult(ids);
    }

    /// <inheritdoc />
    public Task<RiotMatchDto?> GetMatchAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        return Task.FromResult(_matches.FirstOrDefault(m => m.MatchId == matchId));
    }

    /// <summary>Donne le détail d'une partie ; sans appel, Riot renvoie la partie sans détail, comme les versions précédentes la gardaient.</summary>
    /// <param name="matchId">La partie.</param>
    /// <param name="details">Le détail.</param>
    public void SetDetails(string matchId, MatchDetails details) => _matches.Single(m => m.MatchId == matchId).Details = details;

    /// <summary>Donne la chronologie des achats d'une partie.</summary>
    /// <param name="matchId">La partie.</param>
    /// <param name="events">Les achats et annulations, dans l'ordre.</param>
    public void SetItemEvents(string matchId, List<RiotItemEventDto> events) => _itemEvents[matchId] = events;

    /// <inheritdoc />
    public Task<IReadOnlyList<RiotItemEventDto>> GetItemEventsAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        IReadOnlyList<RiotItemEventDto> events = _itemEvents.TryGetValue(matchId, out List<RiotItemEventDto>? known) ? known : new List<RiotItemEventDto>();
        return Task.FromResult(events);
    }

    /// <inheritdoc />
    public Task<LaneDuelDto?> GetLaneDuelAsync(string matchId, string puuid, string opponentChampionName, string region, CancellationToken ct)
    {
        ThrowIfUnavailable();
        return Task.FromResult(_laneDuels.TryGetValue(matchId, out LaneDuelDto? known) ? known : _laneDuel);
    }

    private RiotLeagueEntryDto GetOrCreateEntry(RankedQueue queue)
    {
        if (!_entries.TryGetValue(queue, out RiotLeagueEntryDto? entry))
        {
            // Rang par défaut quand une étape ne parle que du bilan : il n'est pas vérifié par ces scénarios.
            entry = new RiotLeagueEntryDto { Queue = queue, Tier = "GOLD", Division = "II", LeaguePoints = 0 };
            _entries[queue] = entry;
        }

        return entry;
    }

    private void ThrowIfUnavailable()
    {
        if (_isUnavailable)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }
    }

    private static string PlayerKey(string riotId, string region) => $"{riotId}@{region}";
}
