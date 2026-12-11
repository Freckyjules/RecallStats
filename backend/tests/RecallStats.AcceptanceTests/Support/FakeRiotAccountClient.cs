using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux Riot des scénarios : connaît les joueurs déclarés par les étapes, et ignore la casse comme le vrai.</summary>
public class FakeRiotAccountClient : IRiotAccountClient
{
    private readonly Dictionary<string, RiotAccountDto> _players;
    private bool _isUnavailable;

    /// <summary>Simule une panne de Riot : toute recherche lève une exception.</summary>
    public bool IsUnavailable
    {
        get { return _isUnavailable; }
        set { _isUnavailable = value; }
    }

    /// <summary>Initialise un Riot sans aucun joueur.</summary>
    public FakeRiotAccountClient()
    {
        _players = new Dictionary<string, RiotAccountDto>(StringComparer.OrdinalIgnoreCase);
        _isUnavailable = false;
    }

    /// <summary>Déclare un joueur qui a déjà joué sur un serveur.</summary>
    /// <param name="riotId">Riot ID avec sa casse officielle, au format <c>Nom#TAG</c>.</param>
    /// <param name="region">Code du serveur.</param>
    public void AddPlayer(string riotId, string region)
    {
        string[] parts = riotId.Split('#');
        RiotAccountDto account = new RiotAccountDto { Puuid = $"puuid-{riotId}", GameName = parts[0], TagLine = parts[1] };
        _players[Key(riotId, region)] = account;
    }

    /// <summary>Retire un joueur d'un serveur, s'il y était.</summary>
    /// <param name="riotId">Riot ID au format <c>Nom#TAG</c>.</param>
    /// <param name="region">Code du serveur.</param>
    public void RemovePlayer(string riotId, string region) => _players.Remove(Key(riotId, region));

    /// <inheritdoc />
    public Task<RiotAccountDto?> FindLeagueAccountAsync(string gameName, string tagLine, string region, CancellationToken ct)
    {
        if (_isUnavailable)
        {
            throw new ExternalServiceUnavailableException("Riot", "Panne simulée.");
        }

        _players.TryGetValue(Key($"{gameName}#{tagLine}", region), out RiotAccountDto? account);
        return Task.FromResult(account);
    }

    private static string Key(string riotId, string region) => $"{riotId}@{region}";
}
