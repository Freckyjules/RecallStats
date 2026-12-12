using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.MatchupNotes;

/// <summary>Mise en forme d'une partie terminée, dans la liste des dernières parties comme dans la proposition de note.</summary>
public static class RecentGames
{
    /// <summary>Prépare une partie pour l'affichage.</summary>
    /// <param name="match">La partie.</param>
    /// <param name="opponentId">L'adversaire retenu, qui peut avoir été corrigé à la main.</param>
    /// <param name="role">Le rôle joué.</param>
    /// <param name="note">La note de la partie, si elle existe.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="timeProvider">Le fuseau du joueur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>La partie prête à afficher.</returns>
    public static async Task<RecentGameDto> ToDtoAsync(
        PlayedMatch match,
        string opponentId,
        LaneRole role,
        MatchupNote? note,
        IChampionCatalog champions,
        TimeProvider timeProvider,
        CancellationToken ct)
    {
        return new RecentGameDto
        {
            MatchId = match.MatchId,
            Date = StatsPeriodRange.LocalDate(match.GameEndAt, timeProvider),
            QueueLabel = QueueLabel(match.Queue),
            Champion = await champions.GetAsync(match.ChampionName, ct),
            Opponent = await champions.GetAsync(opponentId, ct),
            Role = role,
            RoleLabel = RoleLabels.Of(role),
            Win = match.Win,
            Note = note is null ? null : NoteTexts.ToDto(note, timeProvider)
        };
    }

    private static string QueueLabel(MatchQueue queue)
    {
        return queue switch
        {
            MatchQueue.SoloDuo => "Solo/Duo",
            MatchQueue.Flex => "Flex",
            _ => "Normale"
        };
    }
}
