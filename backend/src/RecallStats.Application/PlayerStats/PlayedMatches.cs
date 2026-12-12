using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.PlayerStats;

/// <summary>Règles communes aux parties enregistrées : conversion depuis Riot, type de partie, pourcentage de victoires.</summary>
public static class PlayedMatches
{
    /// <summary>Type de partie correspondant à une file classée.</summary>
    /// <param name="queue">La file classée.</param>
    /// <returns>Le type de partie.</returns>
    public static MatchQueue ToMatchQueue(RankedQueue queue) => queue == RankedQueue.SoloDuo ? MatchQueue.SoloDuo : MatchQueue.Flex;

    /// <summary>Prépare une partie lue chez Riot pour l'enregistrement local.</summary>
    /// <param name="puuid">Le joueur concerné.</param>
    /// <param name="match">La partie lue chez Riot.</param>
    /// <returns>La partie à enregistrer.</returns>
    public static PlayedMatch ToEntity(string puuid, RiotMatchDto match)
    {
        return new PlayedMatch
        {
            MatchId = match.MatchId,
            Puuid = puuid,
            Queue = match.Queue,
            GameEndAt = match.GameEndAt,
            Win = match.Win,
            IsRemake = match.IsRemake,
            Role = match.Role,
            ChampionName = match.ChampionName,
            OpponentChampionName = match.OpponentChampionName
        };
    }

    /// <summary>Pourcentage de victoires, arrondi à un chiffre après la virgule.</summary>
    /// <param name="wins">Nombre de victoires.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <returns>Le pourcentage, 0 sans partie.</returns>
    public static double WinRate(int wins, int games) => games == 0 ? 0 : Math.Round(wins * 100.0 / games, 1, MidpointRounding.AwayFromZero);
}
