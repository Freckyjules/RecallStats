using Microsoft.Extensions.Options;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.Items;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Lecture progressive des parties de la saison, par paquets qui restent sous la limite d'appels de Riot.</summary>
public class MatchSyncService : IMatchSyncService
{
    /// <summary>Nombre de parties lues par appel ; avec un appel toutes les 20 secondes, on reste sous 100 requêtes en 2 minutes.</summary>
    public const int ChunkSize = 12;

    // Riot n'est réinterrogé sur les nouvelles parties qu'après ce délai.
    private static readonly TimeSpan _relistDelay = TimeSpan.FromSeconds(45);

    // Recouvrement entre deux demandes, pour une partie commencée avant la première et terminée après.
    private static readonly TimeSpan _relistOverlap = TimeSpan.FromHours(2);

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IPlayedMatchRepository _matches;
    private readonly IRiotStatsClient _riot;
    private readonly SeasonMatchIndex _index;
    private readonly SeasonOptions _season;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages, l'accès à Riot, la saison et l'horloge.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="riot">La lecture des données de Riot.</param>
    /// <param name="index">La liste partagée des parties de la saison.</param>
    /// <param name="season">La saison en cours.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    public MatchSyncService(
        IRequestedPlayer requestedPlayer,
        IPlayedMatchRepository matches,
        IRiotStatsClient riot,
        SeasonMatchIndex index,
        IOptions<SeasonOptions> season,
        TimeProvider timeProvider)
    {
        _requestedPlayer = requestedPlayer;
        _matches = matches;
        _riot = riot;
        _index = index;
        _season = season.Value;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<MatchSyncDto>> SyncNextAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        await _index.Semaphore.WaitAsync(ct);
        try
        {
            await RefreshIndexAsync(account, ct);

            List<string> ids = _index.Ids(account.Puuid);
            IReadOnlySet<string> known = await _matches.GetKnownIdsAsync(account.Puuid, ids, ct);
            List<string> pending = ids.Where(id => !known.Contains(id)).ToList();
            List<string> chunk = pending.Take(ChunkSize).ToList();
            foreach (string id in chunk)
            {
                RiotMatchDto? match = await _riot.GetMatchAsync(id, account.Puuid, account.Region, ct);
                if (match is null)
                {
                    _index.MarkUnreadable(id);
                    continue;
                }

                await _matches.AddRangeAsync(new List<PlayedMatch> { PlayedMatches.ToEntity(account.Puuid, match) }, ct);
            }

            // Les objets demandent un appel de plus par partie : ils passent après les parties elles-mêmes, dans la même limite d'appels.
            IReadOnlyList<string> withoutItems = await _matches.GetIdsWithoutItemsAsync(account.Puuid, ChunkSize - chunk.Count, ct);
            foreach (string id in withoutItems)
            {
                IReadOnlyList<RiotItemEventDto> events = await _riot.GetItemEventsAsync(id, account.Puuid, account.Region, ct);
                await _matches.SetPurchasedItemsAsync(account.Puuid, id, ItemPurchases.Kept(events), ct);
            }

            // L'écart de CS à 15 min demande deux appels par partie : il passe en dernier, avec ce qui reste d'appels.
            int laneGapBudget = (ChunkSize - chunk.Count - withoutItems.Count) / 2;
            if (laneGapBudget > 0)
            {
                foreach (PlayedMatch match in await _matches.GetWithoutLaneGapAsync(account.Puuid, laneGapBudget, ct))
                {
                    LaneDuelDto? duel = await _riot.GetLaneDuelAsync(match.MatchId, account.Puuid, match.OpponentChampionName, account.Region, ct);
                    await _matches.SetLaneGapAsync(account.Puuid, match.MatchId, duel is null ? null : LaneGaps.At15(duel), ct);
                }
            }

            return new MatchSyncDto
            {
                Total = ids.Count,
                Pending = pending.Count - chunk.Count,
                ItemsTotal = await _matches.CountLaneMatchesAsync(account.Puuid, false, ct),
                ItemsPending = await _matches.CountLaneMatchesAsync(account.Puuid, true, ct)
            };
        }
        finally
        {
            _index.Semaphore.Release();
        }
    }

    private async Task RefreshIndexAsync(TrackedAccount account, CancellationToken ct)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();
        (DateTimeOffset seasonStart, DateTimeOffset end) = StatsPeriodRange.IntervalWithSeason(StatsPeriod.Season, null, null, _season.Start, _timeProvider);
        foreach (MatchQueue queue in Enum.GetValues<MatchQueue>())
        {
            DateTimeOffset? listedAt = _index.ListedAt(account.Puuid, queue);
            if (listedAt is not null && now - listedAt < _relistDelay)
            {
                continue;
            }

            DateTimeOffset from = listedAt is null ? seasonStart : listedAt.Value - _relistOverlap;
            IReadOnlyList<string> ids = await _riot.GetMatchIdsAsync(account.Puuid, account.Region, queue, from, end, ct);
            _index.Merge(account.Puuid, queue, ids, now);
        }
    }
}
