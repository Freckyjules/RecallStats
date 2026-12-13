using System.Net;
using System.Net.Http.Json;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Lecture des meilleurs joueurs (League-v4, Champion-mastery-v4) et de leurs parties chez Riot.</summary>
public class RiotTopPlayerClient : RiotStatsClient, IRiotTopPlayerClient
{
    private static readonly IReadOnlyList<string> _leagues = new List<string> { "challengerleagues", "grandmasterleagues", "masterleagues" };

    /// <summary>Initialise le client ; le <see cref="HttpClient"/> porte déjà la clé, les délais et les nouvelles tentatives.</summary>
    /// <param name="httpClient">Le client HTTP configuré pour Riot.</param>
    public RiotTopPlayerClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiotTopPlayerDto>> GetTopPlayersAsync(string region, CancellationToken ct)
    {
        List<RiotTopPlayerDto> players = new List<RiotTopPlayerDto>();
        foreach (string league in _leagues)
        {
            Uri uri = new Uri(RiotRouting.PlatformHost(region), $"/lol/league/v4/{league}/by-queue/RANKED_SOLO_5x5");
            using HttpResponseMessage response = await SendAsync(uri, ct);
            EnsureAvailable(response);
            RiotTopLeagueResponse page = await response.Content.ReadFromJsonAsync<RiotTopLeagueResponse>(ct) ?? new RiotTopLeagueResponse();
            players.AddRange(page.Entries.Select(e => new RiotTopPlayerDto { Puuid = e.Puuid, LeaguePoints = e.LeaguePoints }));
        }

        // Un joueur promu entre deux appels apparaît dans deux paliers.
        return players.DistinctBy(p => p.Puuid).ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiotChampionMasteryDto>> GetMostPlayedChampionsAsync(string puuid, string region, int count, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.PlatformHost(region), $"/lol/champion-mastery/v4/champion-masteries/by-puuid/{Uri.EscapeDataString(puuid)}/top?count={count}");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new List<RiotChampionMasteryDto>();
        }

        EnsureAvailable(response);
        List<RiotChampionMasteryResponse>? champions = await response.Content.ReadFromJsonAsync<List<RiotChampionMasteryResponse>>(ct);
        return (champions ?? new List<RiotChampionMasteryResponse>())
            .Select(c => new RiotChampionMasteryDto { ChampionKey = c.ChampionId, LastPlayedAt = DateTimeOffset.FromUnixTimeMilliseconds(c.LastPlayTime) })
            .ToList();
    }
}
