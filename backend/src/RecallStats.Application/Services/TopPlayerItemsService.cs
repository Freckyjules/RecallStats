using RecallStats.Application.Champions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.Items;
using RecallStats.Application.MatchupNotes;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Objets des meilleurs joueurs sur un matchup, calculés sur les parties trouvées jusque-là.</summary>
public class TopPlayerItemsService : ITopPlayerItemsService
{
    private readonly TopPlayerSearches _searches;
    private readonly ITopPlayerRepository _players;
    private readonly ITopPlayerMatchRepository _matches;
    private readonly ITopPlayerSearchRepository _savedSearches;
    private readonly IChampionCatalog _champions;
    private readonly IItemCatalog _items;
    private readonly IPatchCatalog _patches;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec les recherches, ses stockages et les catalogues du jeu.</summary>
    /// <param name="searches">Les recherches demandées.</param>
    /// <param name="players">Les joueurs recensés.</param>
    /// <param name="matches">Les parties trouvées.</param>
    /// <param name="savedSearches">Les recherches enregistrées.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="items">Les objets du jeu.</param>
    /// <param name="patches">Les patchs du jeu.</param>
    /// <param name="timeProvider">L'horloge.</param>
    public TopPlayerItemsService(
        TopPlayerSearches searches,
        ITopPlayerRepository players,
        ITopPlayerMatchRepository matches,
        ITopPlayerSearchRepository savedSearches,
        IChampionCatalog champions,
        IItemCatalog items,
        IPatchCatalog patches,
        TimeProvider timeProvider)
    {
        _searches = searches;
        _players = players;
        _matches = matches;
        _savedSearches = savedSearches;
        _champions = champions;
        _items = items;
        _patches = patches;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<TopPlayerItemsDto>> SearchAsync(MatchupQueryDto query, TopPlayerSource source, CancellationToken ct)
    {
        if (!await ChampionRules.ExistAsync(_champions, ct, query.ChampionId, query.OpponentId))
        {
            return MatchupNoteErrors.UnknownChampion;
        }

        ChampionDto champion = await _champions.GetAsync(query.ChampionId, ct);
        ChampionDto opponent = await _champions.GetAsync(query.OpponentId, ct);
        DateTimeOffset now = _timeProvider.GetUtcNow();
        SearchedMatchup search = _searches.Request(champion.Id, champion.Key, opponent.Id, query.Role, now);
        if (_searches.MustSave(search))
        {
            await _savedSearches.SaveAsync(ToEntity(search), ct);
        }

        IReadOnlyList<string> patches = await _patches.GetRecentAsync(TopPlayerRules.PatchCount, ct);
        List<TopPlayerMatch> matches = (await _matches.GetMatchupAsync(champion.Id, opponent.Id, query.Role, patches, ct))
            .Where(m => source == TopPlayerSource.Master ? m.IsMasterGame : m.IsSpecialistGame)
            .ToList();
        int playersTotal = await _players.CountAsync(false, ct);
        int playersPending = await _players.CountAsync(true, ct);
        int? masterProgress = source == TopPlayerSource.Master ? await GetMasterProgressAsync(ct) : null;
        bool isSearching = source == TopPlayerSource.Master
            ? masterProgress is not null || !_searches.IsDone(search, now) || matches.Any(m => m.PurchasedItems is null)
            : !_searches.IsDone(search, now) || playersTotal == 0 || playersPending > 0;
        return new TopPlayerItemsDto
        {
            Items = MatchupItems.Describe(matches, await _items.GetAllAsync(ct)),
            IsSearching = isSearching,
            IsPaused = _searches.IsPaused,
            PlayersTotal = playersTotal,
            PlayersPending = playersPending,
            MasterProgress = masterProgress
        };
    }

    // Tant que le classement n'est pas lu, aucun joueur Master n'est connu : la lecture n'a pas commencé.
    private async Task<int?> GetMasterProgressAsync(CancellationToken ct)
    {
        int total = await _players.CountMastersAsync(false, ct);
        int read = await _players.CountMastersAsync(true, ct);
        if (total > 0 && read == total)
        {
            return null;
        }

        return total == 0 ? 0 : read * 100 / total;
    }

    private static TopPlayerSearch ToEntity(SearchedMatchup search)
    {
        return new TopPlayerSearch
        {
            ChampionId = search.ChampionId,
            ChampionKey = search.ChampionKey,
            OpponentId = search.OpponentId,
            Role = search.Role,
            RequestedAt = search.RequestedAt
        };
    }
}
