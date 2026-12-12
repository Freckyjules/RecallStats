using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Description d'un matchup et de son historique.</summary>
public class MatchupService : IMatchupService
{
    private readonly IPlayedMatchRepository _matches;
    private readonly IChampionCatalog _champions;

    /// <summary>Initialise le service avec les parties locales et les champions.</summary>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="champions">La liste des champions.</param>
    public MatchupService(IPlayedMatchRepository matches, IChampionCatalog champions)
    {
        _matches = matches;
        _champions = champions;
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
