using System.Net;
using System.Net.Http.Json;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Lecture du classement (League-v4) et des parties classées (Match-v5) chez Riot.</summary>
public class RiotStatsClient : RiotApiClient, IRiotStatsClient
{
    // Maximum autorisé par Riot pour une page d'identifiants de parties.
    private const int MatchIdsPageSize = 100;

    private const int BlueTeamId = 100;

    private const string ItemPurchased = "ITEM_PURCHASED";
    private const string ItemUndo = "ITEM_UNDO";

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
    public async Task<IReadOnlyList<string>> GetMatchIdsAsync(string puuid, string region, MatchQueue queue, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        List<string> ids = new List<string>();
        foreach (int queueId in RiotQueues.QueueIds(queue))
        {
            ids.AddRange(await GetQueueMatchIdsAsync(puuid, region, queueId, from, to, ct));
        }

        // Riot numérote les parties d'un serveur dans l'ordre : trier les remet de la plus récente à la plus ancienne, toutes files mélangées.
        return ids.OrderByDescending(id => long.TryParse(id[(id.IndexOf('_') + 1)..], out long number) ? number : 0).ToList();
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
        MatchQueue? queue = RiotQueues.FromQueueId(match.Info.QueueId);
        if (player is null || queue is null)
        {
            return null;
        }

        // teamPosition est le rôle réellement joué, après les échanges : c'est lui qui désigne aussi l'adversaire de lane.
        LaneRole? role = RiotQueues.FromPosition(player.TeamPosition);
        RiotMatchParticipantResponse? opponent = role is null
            ? null
            : match.Info.Participants.FirstOrDefault(p => p.TeamId != player.TeamId && p.TeamPosition == player.TeamPosition);

        long endMilliseconds = match.Info.GameEndTimestamp ?? match.Info.GameCreation;
        return new RiotMatchDto
        {
            MatchId = matchId,
            Queue = queue.Value,
            GameEndAt = DateTimeOffset.FromUnixTimeMilliseconds(endMilliseconds),
            Win = player.Win,
            IsRemake = player.GameEndedInEarlySurrender,
            Role = role,
            ChampionName = player.ChampionName,
            OpponentChampionName = opponent?.ChampionName ?? string.Empty,
            Patch = string.Join('.', match.Info.GameVersion.Split('.').Take(2)),
            Details = ToDetails(match.Info, player, opponent)
        };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RiotItemEventDto>> GetItemEventsAsync(string matchId, string puuid, string region, CancellationToken ct)
    {
        RiotTimelineResponse? timeline = await GetTimelineAsync(matchId, region, ct);
        if (timeline is null)
        {
            return new List<RiotItemEventDto>();
        }

        int? player = timeline.Info.Participants.FirstOrDefault(p => p.Puuid == puuid)?.ParticipantId;
        return timeline.Info.Frames
            .SelectMany(f => f.Events)
            .Where(e => e.ParticipantId == player && (e.Type == ItemPurchased || (e.Type == ItemUndo && e.BeforeId != 0)))
            .Select(e => new RiotItemEventDto { ItemId = e.Type == ItemUndo ? e.BeforeId : e.ItemId, IsUndo = e.Type == ItemUndo })
            .ToList();
    }

    /// <inheritdoc />
    public async Task<LaneDuelDto?> GetLaneDuelAsync(string matchId, string puuid, string opponentChampionName, string region, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.MatchHost(region), $"/lol/match/v5/matches/{Uri.EscapeDataString(matchId)}");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        EnsureAvailable(response);
        RiotMatchResponse? match = await response.Content.ReadFromJsonAsync<RiotMatchResponse>(ct);
        RiotMatchParticipantResponse? player = match?.Info.Participants.FirstOrDefault(p => p.Puuid == puuid);
        RiotMatchParticipantResponse? opponent = match?.Info.Participants.FirstOrDefault(p =>
            p.TeamId != player?.TeamId && string.Equals(p.ChampionName, opponentChampionName, StringComparison.OrdinalIgnoreCase));
        if (player is null || opponent is null)
        {
            return null;
        }

        RiotTimelineResponse? timeline = await GetTimelineAsync(matchId, region, ct);
        int? playerId = timeline?.Info.Participants.FirstOrDefault(p => p.Puuid == player.Puuid)?.ParticipantId;
        int? opponentId = timeline?.Info.Participants.FirstOrDefault(p => p.Puuid == opponent.Puuid)?.ParticipantId;
        if (timeline is null || playerId is not int me || opponentId is not int him)
        {
            return null;
        }

        return LaneDuels.Read(timeline, me, him);
    }

    // La chronologie : null si Riot ne la connaît pas, une panne s'il ne répond pas.
    private async Task<RiotTimelineResponse?> GetTimelineAsync(string matchId, string region, CancellationToken ct)
    {
        Uri uri = new Uri(RiotRouting.MatchHost(region), $"/lol/match/v5/matches/{Uri.EscapeDataString(matchId)}/timeline");
        using HttpResponseMessage response = await SendAsync(uri, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        EnsureAvailable(response);
        RiotTimelineResponse? timeline = await response.Content.ReadFromJsonAsync<RiotTimelineResponse>(ct);
        return timeline ?? throw new ExternalServiceUnavailableException(ServiceName, "Chronologie Match-v5 vide ou illisible.");
    }

    private static MatchDetails ToDetails(RiotMatchInfoResponse info, RiotMatchParticipantResponse player, RiotMatchParticipantResponse? opponent)
    {
        int teamKills = info.Participants.Where(p => p.TeamId == player.TeamId).Sum(p => p.Kills);
        int[] items = new[] { player.Item0, player.Item1, player.Item2, player.Item3, player.Item4, player.Item5, player.Item6 };
        long duration = info.GameEndTimestamp is null ? info.GameDuration / 1000 : info.GameDuration;
        return new MatchDetails
        {
            Kills = player.Kills,
            Deaths = player.Deaths,
            Assists = player.Assists,
            CreepScore = player.TotalMinionsKilled + player.NeutralMinionsKilled,
            KillParticipation = teamKills == 0 ? 0 : (int)Math.Round((player.Kills + player.Assists) * 100.0 / teamKills, MidpointRounding.AwayFromZero),
            DurationSeconds = (int)duration,
            ItemIds = items.Where(id => id != 0).ToList(),
            KeystoneId = player.Perks.Styles.FirstOrDefault()?.Selections.FirstOrDefault()?.Perk ?? 0,
            SummonerSpellIds = new List<int> { player.Summoner1Id, player.Summoner2Id },
            BlueTeam = info.Participants.Where(p => p.TeamId == BlueTeamId).Select(p => p.ChampionName).ToList(),
            RedTeam = info.Participants.Where(p => p.TeamId != BlueTeamId).Select(p => p.ChampionName).ToList(),
            Opponent = opponent is null ? null : ToOpponent(opponent)
        };
    }

    private static OpponentDetails ToOpponent(RiotMatchParticipantResponse opponent)
    {
        int[] items = new[] { opponent.Item0, opponent.Item1, opponent.Item2, opponent.Item3, opponent.Item4, opponent.Item5, opponent.Item6 };
        return new OpponentDetails
        {
            Kills = opponent.Kills,
            Deaths = opponent.Deaths,
            Assists = opponent.Assists,
            CreepScore = opponent.TotalMinionsKilled + opponent.NeutralMinionsKilled,
            ItemIds = items.Where(id => id != 0).ToList()
        };
    }

    private async Task<List<string>> GetQueueMatchIdsAsync(string puuid, string region, int queueId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        List<string> ids = new List<string>();
        int start = 0;
        while (true)
        {
            Uri uri = new Uri(RiotRouting.MatchHost(region),
                $"/lol/match/v5/matches/by-puuid/{Uri.EscapeDataString(puuid)}/ids"
                + $"?queue={queueId}&startTime={from.ToUnixTimeSeconds()}&endTime={to.ToUnixTimeSeconds()}"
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
}
