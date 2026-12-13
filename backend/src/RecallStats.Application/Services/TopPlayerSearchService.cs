using Microsoft.Extensions.Logging;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.Items;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cherche les parties d'un matchup dans celles des spécialistes du champion, une lecture à la fois.</summary>
public class TopPlayerSearchService : ITopPlayerSearchService
{
    // Les joueurs rejouent : leurs listes de parties, et les recherches terminées, sont revues de temps en temps.
    private static readonly TimeSpan _listLifetime = TimeSpan.FromHours(6);
    private static readonly TimeSpan _doneLifetime = TimeSpan.FromMinutes(30);

    // Tant que le recensement n'est pas fini, de nouveaux spécialistes peuvent apparaître à tout moment.
    private static readonly TimeSpan _doneLifetimeDuringSurvey = TimeSpan.FromMinutes(1);

    private readonly TopPlayerSearches _searches;
    private readonly ITopPlayerRepository _players;
    private readonly ITopPlayerMatchRepository _matches;
    private readonly IRiotTopPlayerClient _riot;
    private readonly IRiotCallBudget _budget;
    private readonly IPatchCatalog _patches;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<TopPlayerSearchService> _logger;

    /// <summary>Initialise le service avec les recherches demandées, ses stockages et l'accès à Riot.</summary>
    /// <param name="searches">Les recherches demandées.</param>
    /// <param name="players">Les joueurs recensés.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="riot">La lecture des parties.</param>
    /// <param name="budget">Les appels encore disponibles.</param>
    /// <param name="patches">Les patchs du jeu.</param>
    /// <param name="timeProvider">L'horloge.</param>
    /// <param name="logger">Le journal.</param>
    public TopPlayerSearchService(
        TopPlayerSearches searches,
        ITopPlayerRepository players,
        ITopPlayerMatchRepository matches,
        IRiotTopPlayerClient riot,
        IRiotCallBudget budget,
        IPatchCatalog patches,
        TimeProvider timeProvider,
        ILogger<TopPlayerSearchService> logger)
    {
        _searches = searches;
        _players = players;
        _matches = matches;
        _riot = riot;
        _budget = budget;
        _patches = patches;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<bool> SearchNextAsync(string region, CancellationToken ct)
    {
        IReadOnlyList<SearchedMatchup> pending = _searches.Pending(region, _timeProvider.GetUtcNow());
        if (pending.Count == 0 || !_budget.CanReadItems(region))
        {
            return false;
        }

        IReadOnlyList<string> patches = await _patches.GetRecentAsync(TopPlayerRules.PatchCount, ct);
        if (patches.Count == 0)
        {
            return false;
        }

        try
        {
            foreach (SearchedMatchup matchup in pending)
            {
                IReadOnlyList<TopPlayerMatch> found = await _matches.GetMatchupAsync(matchup.ChampionId, matchup.OpponentId, matchup.Role, patches, ct);
                bool needsMore = found.Count < TopPlayerRules.EnoughGames;
                bool hasRead = await ReadItemsAsync(found, region, ct);
                if (!hasRead && needsMore && !_budget.CanSearchMatches(region))
                {
                    // Rien à afficher de plus pour ce matchup avant que des appels se libèrent.
                    continue;
                }

                if (hasRead || (needsMore && await ReadPlayerAsync(matchup, region, patches, ct)))
                {
                    _searches.ReportAnswer(region, true);
                    return true;
                }

                TimeSpan lifetime = await _players.CountAsync(true, ct) > 0 ? _doneLifetimeDuringSurvey : _doneLifetime;
                _searches.MarkDone(matchup, region, _timeProvider.GetUtcNow() + lifetime);
            }
        }
        catch (ExternalServiceUnavailableException ex)
        {
            _searches.ReportAnswer(region, false);
            _logger.LogWarning(ex, "Recherche des parties des meilleurs joueurs en pause sur {Region}", region);
        }

        return false;
    }

    // Les objets d'abord : c'est ce qui fait apparaître une partie trouvée à l'écran.
    private async Task<bool> ReadItemsAsync(IReadOnlyList<TopPlayerMatch> found, string region, CancellationToken ct)
    {
        TopPlayerMatch? match = found.FirstOrDefault(m => m.Region == region && m.PurchasedItems is null);
        if (match is null)
        {
            return false;
        }

        IReadOnlyList<RiotItemEventDto> events = await _riot.GetItemEventsAsync(match.MatchId, match.Puuid, region, ct);
        await _matches.SetPurchasedItemsAsync(match.Id, ItemPurchases.Kept(events), ct);
        return true;
    }

    private async Task<bool> ReadPlayerAsync(SearchedMatchup matchup, string region, IReadOnlyList<string> patches, CancellationToken ct)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();
        IReadOnlyList<TopPlayer> specialists = await _players.GetSpecialistsAsync(region, matchup.ChampionKey, ct);
        TopPlayer? player = specialists
            .Where(p => NeedsListing(_searches.FindList(p.Puuid), now) || _searches.FindList(p.Puuid)?.HasPending == true)
            .MaxBy(p => _searches.FindList(p.Puuid)?.ChanceOf(matchup.ChampionId) ?? TopPlayerMatchList.UnknownChance);
        if (player is null)
        {
            return false;
        }

        TopPlayerMatchList? list = _searches.FindList(player.Puuid);
        if (list is null || NeedsListing(list, now))
        {
            await ListAsync(player, now, ct);
            return true;
        }

        RiotMatchDto? match = await _riot.GetMatchAsync(list.Next, player.Puuid, region, ct);
        list.Skip();
        if (match is null)
        {
            return true;
        }

        if (!patches.Contains(match.Patch))
        {
            list.Close();
            return true;
        }

        await _matches.AddAsync(ToEntity(player, match), ct);
        list.AddRead(match.ChampionName);
        return true;
    }

    private async Task ListAsync(TopPlayer player, DateTimeOffset now, CancellationToken ct)
    {
        IReadOnlyList<string> ids = await _riot.GetMatchIdsAsync(player.Puuid, player.Region, MatchQueue.SoloDuo, now - TopPlayerRules.MatchPeriod, now, ct);
        IReadOnlyList<TopPlayerMatch> read = await _matches.GetReadAsync(player.Puuid, ct);
        HashSet<string> readIds = read.Select(m => m.MatchId).ToHashSet();
        _searches.SetList(player.Puuid, new TopPlayerMatchList(ids.Where(id => !readIds.Contains(id)), read.Select(m => m.ChampionName).ToList(), now));
    }

    private static bool NeedsListing(TopPlayerMatchList? list, DateTimeOffset now) => list is null || (!list.HasPending && now - list.ListedAt >= _listLifetime);

    private static TopPlayerMatch ToEntity(TopPlayer player, RiotMatchDto match)
    {
        return new TopPlayerMatch
        {
            MatchId = match.MatchId,
            Puuid = player.Puuid,
            Region = player.Region,
            Patch = match.Patch,
            Win = match.Win,
            IsRemake = match.IsRemake,
            Role = match.Role,
            ChampionName = match.ChampionName,
            OpponentChampionName = match.OpponentChampionName
        };
    }
}
