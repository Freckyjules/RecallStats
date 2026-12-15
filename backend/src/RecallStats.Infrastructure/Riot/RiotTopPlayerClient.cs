using System.Net;
using System.Net.Http.Json;
using RecallStats.Application.Dtos;
using RecallStats.Application.Common;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Enums;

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
            players.AddRange(page.Entries.Select(ToDto));
        }

        foreach (RiotTopPlayerDto player in players)
        {
            player.IsMaster = true;
        }

        // Un joueur promu entre deux appels apparaît dans deux paliers.
        return players.DistinctBy(p => p.Puuid).ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiotMatchPlayerDto>> GetMatchPlayersAsync(string matchId, string region, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.MatchHost(region), $"/lol/match/v5/matches/{Uri.EscapeDataString(matchId)}");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return new List<RiotMatchPlayerDto>();
        }

        EnsureAvailable(response);
        RiotMatchResponse? match = await response.Content.ReadFromJsonAsync<RiotMatchResponse>(ct);
        if (match is null)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Réponse Match-v5 vide ou illisible.");
        }

        MatchQueue? queue = RiotQueues.FromQueueId(match.Info.QueueId);
        if (queue is null)
        {
            return new List<RiotMatchPlayerDto>();
        }

        string patch = string.Join('.', match.Info.GameVersion.Split('.').Take(2));
        List<RiotMatchPlayerDto> players = new List<RiotMatchPlayerDto>();
        foreach (RiotMatchParticipantResponse player in match.Info.Participants)
        {
            // teamPosition est le rôle réellement joué, après les échanges : c'est lui qui désigne aussi l'adversaire de lane.
            LaneRole? role = RiotQueues.FromPosition(player.TeamPosition);
            RiotMatchParticipantResponse? opponent = role is null
                ? null
                : match.Info.Participants.FirstOrDefault(p => p.TeamId != player.TeamId && p.TeamPosition == player.TeamPosition);
            players.Add(new RiotMatchPlayerDto
            {
                Puuid = player.Puuid,
                Queue = queue.Value,
                Patch = patch,
                Win = player.Win,
                IsRemake = player.GameEndedInEarlySurrender,
                Role = role,
                ChampionName = player.ChampionName,
                OpponentChampionName = opponent?.ChampionName ?? string.Empty
            });
        }

        return players;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiotTopPlayerDto>> GetDiamondPlayersAsync(string region, int page, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.PlatformHost(region), $"/lol/league/v4/entries/RANKED_SOLO_5x5/DIAMOND/I?page={page}");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        EnsureAvailable(response);
        List<RiotTopLeagueEntryResponse>? entries = await response.Content.ReadFromJsonAsync<List<RiotTopLeagueEntryResponse>>(ct);
        return (entries ?? new List<RiotTopLeagueEntryResponse>()).Select(ToDto).ToList();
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

    private static RiotTopPlayerDto ToDto(RiotTopLeagueEntryResponse entry) => new RiotTopPlayerDto { Puuid = entry.Puuid, LeaguePoints = entry.LeaguePoints };
}
