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

/// <summary>Résultats du joueur par matchup, calculés sur les parties gardées en local.</summary>
public class MatchupPreparationService : IMatchupPreparationService
{
    /// <summary>Parties nécessaires pour dire qu'un matchup est difficile ou réussi.</summary>
    public const int JudgedGames = 5;

    /// <summary>Parties nécessaires pour qu'un champion soit classé d'après son pourcentage.</summary>
    public const int RankedGames = 3;

    private const int HighlightsCount = 4;
    private const double EvenWinRate = 50;

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IPlayedMatchRepository _matches;
    private readonly IMatchupNoteRepository _notes;
    private readonly IChampionCatalog _champions;

    /// <summary>Initialise le service avec le joueur, ses parties, ses notes et les champions.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="notes">Les notes de matchup.</param>
    /// <param name="champions">La liste des champions.</param>
    public MatchupPreparationService(IRequestedPlayer requestedPlayer, IPlayedMatchRepository matches, IMatchupNoteRepository notes, IChampionCatalog champions)
    {
        _requestedPlayer = requestedPlayer;
        _matches = matches;
        _notes = notes;
        _champions = champions;
    }

    /// <inheritdoc />
    public async Task<Result<MatchupOverviewDto>> GetOverviewAsync(MatchupOverviewQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        List<MatchupSummaryDto> matchups = await SummarizeAsync(account.Puuid, ct);
        List<MatchupSummaryDto> judged = matchups.Where(m => m.Games >= JudgedGames).ToList();
        return new MatchupOverviewDto
        {
            MostPlayed = matchups.Take(query.Count).ToList(),
            HasMore = matchups.Count > query.Count,
            Difficult = judged.Where(m => m.WinRate < EvenWinRate).OrderBy(m => m.WinRate).Take(HighlightsCount).ToList(),
            Strengths = judged.Where(m => m.WinRate > EvenWinRate).OrderByDescending(m => m.WinRate).Take(HighlightsCount).ToList()
        };
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MatchupSummaryDto>>> GetAgainstAsync(OpponentQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        if (!await ChampionRules.ExistAsync(_champions, ct, query.OpponentId))
        {
            return MatchupNoteErrors.UnknownChampion;
        }

        // Une seule victoire ferait 100 % : les champions à peine joués passent après les autres.
        List<MatchupSummaryDto> matchups = await SummarizeAsync(account.Puuid, ct);
        return matchups
            .Where(m => m.Role == query.Role && string.Equals(m.Opponent.Id, query.OpponentId, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.Games >= RankedGames)
            .ThenByDescending(m => m.WinRate)
            .ToList();
    }

    // Du plus joué au moins joué ; à égalité, par nom, pour que l'ordre ne change pas d'un affichage à l'autre.
    private async Task<List<MatchupSummaryDto>> SummarizeAsync(string puuid, CancellationToken ct)
    {
        IReadOnlyList<MatchupRecord> records = await _matches.GetMatchupRecordsAsync(puuid, ct);
        IReadOnlyList<MatchupNote> notes = await _notes.GetAllAsync(puuid, ct);
        Dictionary<(string Champion, string Opponent, LaneRole Role), int> notesCount = notes
            .GroupBy(n => KeyOf(n.ChampionId, n.OpponentId, n.Role))
            .ToDictionary(g => g.Key, g => g.Count());

        List<MatchupSummaryDto> matchups = new List<MatchupSummaryDto>();
        foreach (IGrouping<(string Champion, string Opponent, LaneRole Role), MatchupRecord> group in records.GroupBy(r => KeyOf(r.ChampionId, r.OpponentId, r.Role)))
        {
            MatchupRecord first = group.First();
            int games = group.Sum(r => r.Games);
            int wins = group.Sum(r => r.Wins);
            matchups.Add(new MatchupSummaryDto
            {
                Champion = await _champions.GetAsync(first.ChampionId, ct),
                Opponent = await _champions.GetAsync(first.OpponentId, ct),
                Role = first.Role,
                RoleLabel = RoleLabels.Of(first.Role),
                Games = games,
                Wins = wins,
                WinRate = PlayedMatches.WinRate(wins, games),
                NotesCount = notesCount.GetValueOrDefault(group.Key)
            });
        }

        return matchups
            .OrderByDescending(m => m.Games)
            .ThenBy(m => m.Champion.Name, StringComparer.Ordinal)
            .ThenBy(m => m.Opponent.Name, StringComparer.Ordinal)
            .ThenBy(m => m.Role)
            .ToList();
    }

    // Riot n'écrit pas toujours un identifiant avec la même casse (FiddleSticks, Fiddlesticks).
    private static (string Champion, string Opponent, LaneRole Role) KeyOf(string championId, string opponentId, LaneRole role)
    {
        return (championId.ToUpperInvariant(), opponentId.ToUpperInvariant(), role);
    }
}
