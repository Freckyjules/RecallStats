using System.Net;
using System.Net.Http.Json;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Enums;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Lecture du classement (League-v4) et des parties classées (Match-v5) chez Riot.</summary>
public class RiotStatsClient : RiotApiClient, IRiotStatsClient
{
    // Maximum autorisé par Riot pour une page d'identifiants de parties.
    private const int MatchIdsPageSize = 100;

    /// <summary>Initialise le client ; le <see cref="HttpClient"/> porte déjà la clé, les délais et les nouvelles tentatives.</summary>
    /// <param name="httpClient">Le client HTTP configuré pour Riot.</param>
    public RiotStatsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiotLeagueEntryDto>> GetLeagueEntriesAsync(string puuid, string region, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.PlatformHost(region), $"/lol/league/v4/entries/by-puuid/{Uri.EscapeDataString(puuid)}");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        EnsureAvailable(response);

        List<RiotLeagueEntryResponse>? entries = await response.Content.ReadFromJsonAsync<List<RiotLeagueEntryResponse>>(ct);
        List<RiotLeagueEntryDto> result = new List<RiotLeagueEntryDto>();
        foreach (RiotLeagueEntryResponse entry in entries ?? new List<RiotLeagueEntryResponse>())
        {
            RankedQueue? queue = RiotQueues.FromQueueType(entry.QueueType);
            if (queue is null)
            {
                continue;
            }

            result.Add(new RiotLeagueEntryDto
            {
                Queue = queue.Value,
                Tier = entry.Tier,
                Division = entry.Rank,
                LeaguePoints = entry.LeaguePoints,
                Wins = entry.Wins,
                Losses = entry.Losses
            });
        }

        return result;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, RankedQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        List<string> ids = new List<string>();
        int start = 0;
        while (true)
        {
            Uri uri = new Uri(RiotRouting.MatchHost(region),
                $"/lol/match/v5/matches/by-puuid/{Uri.EscapeDataString(puuid)}/ids"
                + $"?queue={RiotQueues.QueueId(queue)}&startTime={from.ToUnixTimeSeconds()}&endTime={to.ToUnixTimeSeconds()}"
                + $"&start={start}&count={MatchIdsPageSize}");
            using HttpResponseMessage response = await SendAsync(uri, ct);
            EnsureAvailable(response);

            List<string> page = await response.Content.ReadFromJsonAsync<List<string>>(ct) ?? new List<string>();
            ids.AddRange(page);
            if (page.Count < MatchIdsPageSize)
            {
                return ids;
            }

            start += MatchIdsPageSize;
        }
    }

    /// <inheritdoc />
    public async Task<RiotMatchDto?> GetMatchAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.MatchHost(region), $"/lol/match/v5/matches/{Uri.EscapeDataString(matchId)}");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        EnsureAvailable(response);
        RiotMatchResponse? match = await response.Content.ReadFromJsonAsync<RiotMatchResponse>(ct);
        if (match is null)
        {
            throw new ExternalServiceUnavailableException(ServiceName, "Réponse Match-v5 vide ou illisible.");
        }

        RiotMatchParticipantResponse? player = match.Info.Participants.FirstOrDefault(p => p.Puuid == puuid);
        RankedQueue? queue = RiotQueues.FromQueueId(match.Info.QueueId);
        if (player is null || queue is null)
        {
            return null;
        }

        long endMilliseconds = match.Info.GameEndTimestamp ?? match.Info.GameCreation;
        return new RiotMatchDto
        {
            MatchId = matchId,
            Queue = queue.Value,
            GameEndAt = DateTimeOffset.FromUnixTimeMilliseconds(endMilliseconds),
            Win = player.Win,
            IsRemake = player.GameEndedInEarlySurrender,
            Role = player.TeamPosition,
            ChampionName = player.ChampionName
        };
    }
}
