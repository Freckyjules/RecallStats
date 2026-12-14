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

    /// <summary>File classée d'un type de partie.</summary>
    /// <param name="queue">Le type de partie.</param>
    /// <returns>La file, ou <c>null</c> si ce type ne rapporte pas de LP.</returns>
    public static RankedQueue? ToRankedQueue(MatchQueue queue)
    {
        return queue switch
        {
            MatchQueue.SoloDuo => RankedQueue.SoloDuo,
            MatchQueue.Flex => RankedQueue.Flex,
            _ => null
        };
    }

    /// <summary>Libellé d'un type de partie.</summary>
    /// <param name="queue">Le type de partie.</param>
    /// <returns>« Solo/Duo », « Flex » ou « Normale ».</returns>
    public static string QueueLabel(MatchQueue queue) => ToRankedQueue(queue) is RankedQueue ranked ? RankLabels.Queue(ranked) : "Normale";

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
            OpponentChampionName = match.OpponentChampionName,
            Details = match.Details
        };
    }

    /// <summary>Pourcentage de victoires, arrondi à un chiffre après la virgule.</summary>
    /// <param name="wins">Nombre de victoires.</param>
    /// <param name="games">Nombre de parties.</param>
    /// <returns>Le pourcentage, 0 sans partie.</returns>
    public static double WinRate(int wins, int games) => Percentage(wins, games);

    /// <summary>Calcule une part, en pourcentage arrondi à une décimale.</summary>
    /// <param name="part">La part.</param>
    /// <param name="total">Le total.</param>
    /// <returns>Le pourcentage, ou 0 si le total est nul.</returns>
    public static double Percentage(int part, int total) => total == 0 ? 0 : Math.Round(part * 100.0 / total, 1, MidpointRounding.AwayFromZero);
}
