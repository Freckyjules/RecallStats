using RecallStats.Application.Champions;
using RecallStats.Application.Common;
using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.Items;
using RecallStats.Application.MatchupNotes;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Description d'un matchup et de son historique.</summary>
public class MatchupService : IMatchupService
{
    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IPlayedMatchRepository _matches;
    private readonly IGameDebriefRepository _debriefs;
    private readonly IChampionCatalog _champions;
    private readonly IItemCatalog _items;

    /// <summary>Initialise le service avec le compte suivi, les parties locales et les champions.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="debriefs">Les débriefs, pour l'historique du matchup.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="items">Les objets du jeu.</param>
    public MatchupService(IRequestedPlayer requestedPlayer, IPlayedMatchRepository matches, IGameDebriefRepository debriefs, IChampionCatalog champions, IItemCatalog items)
    {
        _requestedPlayer = requestedPlayer;
        _matches = matches;
        _debriefs = debriefs;
        _champions = champions;
        _items = items;
    }

    /// <inheritdoc />
    public async Task<Result<MatchupDto>> GetAsync(MatchupQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        if (!await ChampionRules.ExistAsync(_champions, ct, query.ChampionId, query.OpponentId))
        {
            return MatchupNoteErrors.UnknownChampion;
        }

        return await DescribeAsync(account.Puuid, query.ChampionId, query.OpponentId, query.Role, ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ChampionDto>> SearchChampionsAsync(string? text, CancellationToken ct)
    {
        return ChampionSearch.Find(await _champions.GetAllAsync(ct), text);
    }

    /// <inheritdoc />
    public async Task<MatchupDto> DescribeAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> matches = await _matches.GetMatchupAsync(puuid, championId, opponentId, role, ct);
        List<PlayedMatch> counted = matches.Where(m => !m.IsRemake).ToList();
        int wins = counted.Count(m => m.Win);
        List<MatchDetails> details = counted.Select(m => m.Details).OfType<MatchDetails>().ToList();
        List<int> gaps = details.Where(d => d.Opponent is not null).Select(d => d.CreepScore - d.Opponent!.CreepScore).ToList();
        return new MatchupDto
        {
            Champion = await _champions.GetAsync(championId, ct),
            Opponent = await _champions.GetAsync(opponentId, ct),
            Role = role,
            RoleLabel = RoleLabels.Of(role),
            Games = counted.Count,
            Wins = wins,
            WinRate = PlayedMatches.WinRate(wins, counted.Count),
            AverageKills = details.Count == 0 ? null : details.Average(d => d.Kills),
            AverageDeaths = details.Count == 0 ? null : details.Average(d => d.Deaths),
            AverageAssists = details.Count == 0 ? null : details.Average(d => d.Assists),
            AverageCreepScoreGap = gaps.Count == 0 ? null : gaps.Average(),
            Items = MatchupItems.Describe(counted, await _items.GetAllAsync(ct)),
            History = DebriefHistory.Of(await _debriefs.GetMatchupAsync(puuid, championId, opponentId, role, ct))
        };
    }
}
