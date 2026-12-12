using RecallStats.Application.Champions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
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
    private readonly ITrackedAccountRepository _trackedAccounts;
    private readonly IPlayedMatchRepository _matches;
    private readonly IChampionCatalog _champions;

    /// <summary>Initialise le service avec le compte suivi, les parties locales et les champions.</summary>
    /// <param name="trackedAccounts">Le stockage du compte suivi.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="champions">La liste des champions.</param>
    public MatchupService(ITrackedAccountRepository trackedAccounts, IPlayedMatchRepository matches, IChampionCatalog champions)
    {
        _trackedAccounts = trackedAccounts;
        _matches = matches;
        _champions = champions;
    }

    /// <inheritdoc />
    public async Task<Result<MatchupDto>> GetAsync(MatchupQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _trackedAccounts.GetAsync(ct);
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
        return new MatchupDto
        {
            Champion = await _champions.GetAsync(championId, ct),
            Opponent = await _champions.GetAsync(opponentId, ct),
            Role = role,
            RoleLabel = RoleLabels.Of(role),
            Games = counted.Count,
            Wins = wins,
            WinRate = PlayedMatches.WinRate(wins, counted.Count)
        };
    }
}
