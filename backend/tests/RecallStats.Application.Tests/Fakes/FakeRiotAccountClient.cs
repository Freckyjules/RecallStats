using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Faux Riot : connaît les joueurs qu'on lui déclare, et ignore la casse comme le vrai.</summary>
public class FakeRiotAccountClient : IRiotAccountClient
{
    private readonly Dictionary<string, RiotAccountDto> _players;
    private readonly Dictionary<string, RiotSummonerDto> _summoners;
    private bool _isUnavailable;
    private int _callCount;

    /// <summary>Simule une panne de Riot : toute recherche lève une exception.</summary>
    public bool IsUnavailable
    {
        get { return _isUnavailable; }
        set { _isUnavailable = value; }
    }

    /// <summary>Nombre de recherches reçues.</summary>
    public int CallCount
    {
        get { return _callCount; }
    }

    /// <summary>Initialise un Riot sans aucun joueur.</summary>
    public FakeRiotAccountClient()
    {
        _players = new Dictionary<string, RiotAccountDto>(StringComparer.OrdinalIgnoreCase);
        _summoners = new Dictionary<string, RiotSummonerDto>();
        _isUnavailable = false;
        _callCount = 0;
    }

    /// <summary>Déclare un joueur qui a déjà joué sur un serveur.</summary>
    /// <param name="gameName">Nom du Riot ID, avec sa casse officielle.</param>
    /// <param name="tagLine">Tag du Riot ID, avec sa casse officielle.</param>
    /// <param name="region">Code du serveur.</param>
    public void AddPlayer(string gameName, string tagLine, string region)
    {
        RiotAccountDto account = new RiotAccountDto { Puuid = $"puuid-{gameName}-{tagLine}", GameName = gameName, TagLine = tagLine };
        _players[Key(gameName, tagLine, region)] = account;
    }

    /// <inheritdoc />
    public Task<RiotAccountDto?> FindLeagueAccountAsync(string gameName, string tagLine, string region, CancellationToken ct)
    {
        _callCount++;
        if (_isUnavailable)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }

        _players.TryGetValue(Key(gameName, tagLine, region), out RiotAccountDto? account);
        return Task.FromResult(account);
    }

    /// <summary>Donne à un joueur une icône de profil et un niveau.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <param name="profileIconId">Numéro de l'icône.</param>
    /// <param name="summonerLevel">Niveau du compte.</param>
    public void SetSummoner(string puuid, int profileIconId, int summonerLevel)
    {
        _summoners[puuid] = new RiotSummonerDto { ProfileIconId = profileIconId, SummonerLevel = summonerLevel };
    }

    /// <inheritdoc />
    public Task<RiotSummonerDto?> GetSummonerAsync(string puuid, string region, CancellationToken ct)
    {
        _callCount++;
        if (_isUnavailable)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }

        _summoners.TryGetValue(puuid, out RiotSummonerDto? summoner);
        return Task.FromResult(summoner);
    }

    private static string Key(string gameName, string tagLine, string region) => $"{gameName}#{tagLine}@{region}";
}
