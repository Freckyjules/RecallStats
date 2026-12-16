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

/// <summary>Cas d'usage de la liste des parties.</summary>
public class GameListService : IGameListService
{
    // Une page à la fois : la lecture des parties de la saison partage la même limite d'appels.
    private const int MaxDetailReads = 10;

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IPlayedMatchRepository _matches;
    private readonly IRankSnapshotRepository _snapshots;
    private readonly IRiotStatsClient _riot;
    private readonly IChampionCatalog _champions;
    private readonly IItemCatalog _items;
    private readonly ILoadoutCatalog _loadouts;

    /// <summary>Initialise le service avec ses stockages, l'accès à Riot et les catalogues du jeu.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="snapshots">Les relevés de rang.</param>
    /// <param name="riot">La lecture des données de Riot.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="items">Les objets du jeu.</param>
    /// <param name="loadouts">Les runes et les sorts d'invocateur.</param>
    public GameListService(
        IRequestedPlayer requestedPlayer,
        IPlayedMatchRepository matches,
        IRankSnapshotRepository snapshots,
        IRiotStatsClient riot,
        IChampionCatalog champions,
        IItemCatalog items,
        ILoadoutCatalog loadouts)
    {
        _requestedPlayer = requestedPlayer;
        _matches = matches;
        _snapshots = snapshots;
        _riot = riot;
        _champions = champions;
        _items = items;
        _loadouts = loadouts;
    }

    /// <inheritdoc />
    public async Task<Result<GameListDto>> GetAsync(GameListQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        // Une de plus que demandé, pour savoir s'il en reste.
        IReadOnlyList<PlayedMatch> latest = query.IsMatchup && query is { ChampionId: string championId, OpponentId: string opponentId, Role: LaneRole role }
            ? await _matches.GetLatestOfMatchupAsync(account.Puuid, championId, opponentId, role, query.Count + 1, ct)
            : await _matches.GetLatestAsync(account.Puuid, query.Queue, query.Count + 1, ct);
        List<PlayedMatch> shown = latest.Take(query.Count).ToList();
        await ReadMissingDetailsAsync(account, shown, ct);

        Dictionary<string, int> changes = await GetLeaguePointsAsync(account.Puuid, shown, ct);
        GameListDto list = new GameListDto { HasMore = latest.Count > query.Count, HasMissingDetails = shown.Any(IsIncomplete) };
        foreach (PlayedMatch match in shown)
        {
            list.Games.Add(await DescribeAsync(match, changes, ct));
        }

        return list;
    }

    private async Task ReadMissingDetailsAsync(TrackedAccount account, List<PlayedMatch> shown, CancellationToken ct)
    {
        try
        {
            foreach (PlayedMatch match in shown.Where(IsIncomplete).Take(MaxDetailReads))
            {
                RiotMatchDto? read = await _riot.GetMatchAsync(match.MatchId, account.Puuid, account.Region, ct);
                if (read?.Details is null)
                {
                    continue;
                }

                match.Details = read.Details;
                await _matches.SetDetailsAsync(account.Puuid, match.MatchId, read.Details, ct);
            }
        }
        catch (ExternalServiceUnavailableException)
        {
            // Le résultat, le champion et les LP sont déjà connus : la liste s'affiche quand même, et dit ce qui manque.
        }
    }

    // Une partie lue avant qu'on garde les chiffres de l'adversaire est relue, s'il y en avait un.
    private static bool IsIncomplete(PlayedMatch match) => match.Details is null || (match.Details.Opponent is null && match.OpponentChampionName.Length > 0);

    private async Task<Dictionary<string, int>> GetLeaguePointsAsync(string puuid, List<PlayedMatch> shown, CancellationToken ct)
    {
        Dictionary<string, int> changes = new Dictionary<string, int>();
        foreach (RankedQueue queue in shown.Select(m => PlayedMatches.ToRankedQueue(m.Queue)).OfType<RankedQueue>().Distinct())
        {
            // Toute la file est nécessaire : la partie d'avant et celle d'après disent à laquelle un relevé appartient.
            IReadOnlyList<PlayedMatch> played = await _matches.GetAsync(puuid, PlayedMatches.ToMatchQueue(queue), DateTimeOffset.MinValue, DateTimeOffset.MaxValue, ct);
            IReadOnlyList<RankSnapshot> snapshots = await _snapshots.GetAsync(puuid, queue, null, null, ct);
            foreach ((string matchId, int change) in LeaguePointsChanges.ByMatch(played, snapshots))
            {
                changes[matchId] = change;
            }
        }

        return changes;
    }

    private async Task<GameDto> DescribeAsync(PlayedMatch match, Dictionary<string, int> changes, CancellationToken ct)
    {
        return new GameDto
        {
            MatchId = match.MatchId,
            GameEndAt = match.GameEndAt,
            QueueLabel = PlayedMatches.QueueLabel(match.Queue),
            Win = match.Win,
            IsRemake = match.IsRemake,
            HasLeaguePoints = PlayedMatches.ToRankedQueue(match.Queue) is not null && !match.IsRemake,
            LeaguePointsChange = changes.TryGetValue(match.MatchId, out int change) ? change : null,
            Champion = await _champions.GetAsync(match.ChampionName, ct),
            Opponent = match.OpponentChampionName.Length > 0 ? await _champions.GetAsync(match.OpponentChampionName, ct) : null,
            Role = match.Role,
            Details = match.Details is null ? null : await DescribeAsync(match.Details, ct)
        };
    }

    private async Task<GameDetailsDto> DescribeAsync(MatchDetails details, CancellationToken ct)
    {
        IReadOnlyDictionary<int, CatalogItem> items = await _items.GetAllAsync(ct);
        IReadOnlyDictionary<int, IconDto> runes = await _loadouts.GetRunesAsync(ct);
        IReadOnlyDictionary<int, IconDto> spells = await _loadouts.GetSummonerSpellsAsync(ct);
        return new GameDetailsDto
        {
            Kills = details.Kills,
            Deaths = details.Deaths,
            Assists = details.Assists,
            CreepScore = details.CreepScore,
            KillParticipation = details.KillParticipation,
            DurationSeconds = details.DurationSeconds,
            Items = ToItems(details.ItemIds, items),
            Keystone = runes.GetValueOrDefault(details.KeystoneId),
            SummonerSpells = details.SummonerSpellIds.Where(spells.ContainsKey).Select(id => spells[id]).ToList(),
            BlueTeam = await GetChampionsAsync(details.BlueTeam, ct),
            RedTeam = await GetChampionsAsync(details.RedTeam, ct),
            Opponent = details.Opponent is null ? null : new GameOpponentDto
            {
                Kills = details.Opponent.Kills,
                Deaths = details.Opponent.Deaths,
                Assists = details.Opponent.Assists,
                CreepScore = details.Opponent.CreepScore,
                Items = ToItems(details.Opponent.ItemIds, items)
            }
        };
    }

    private static List<ItemDto> ToItems(List<int> itemIds, IReadOnlyDictionary<int, CatalogItem> items)
    {
        return itemIds.Where(items.ContainsKey).Select(id => new ItemDto { Id = id, Name = items[id].Name, ImageUrl = items[id].ImageUrl }).ToList();
    }

    private async Task<List<ChampionDto>> GetChampionsAsync(List<string> championIds, CancellationToken ct)
    {
        List<ChampionDto> champions = new List<ChampionDto>();
        foreach (string id in championIds)
        {
            champions.Add(await _champions.GetAsync(id, ct));
        }

        return champions;
    }
}
