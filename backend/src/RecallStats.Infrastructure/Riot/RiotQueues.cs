using RecallStats.Domain.Enums;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Correspondance entre les files de l'application et leurs codes chez Riot.</summary>
public static class RiotQueues
{
    /// <summary>Identifiant Match-v5 de la classée Solo/Duo.</summary>
    public const int SoloDuoQueueId = 420;

    /// <summary>Identifiant Match-v5 de la classée Flex.</summary>
    public const int FlexQueueId = 440;

    // Normales sur la Faille : sélection alternée, sélection aveugle, Swiftplay et partie rapide.
    private static readonly IReadOnlyList<int> _normalQueueIds = new List<int> { 400, 430, 480, 490 };

    /// <summary>Identifiants Match-v5 d'un type de partie ; les normales en regroupent plusieurs.</summary>
    /// <param name="queue">Le type de partie.</param>
    /// <returns>Les identifiants de file chez Riot.</returns>
    public static IReadOnlyList<int> QueueIds(MatchQueue queue)
    {
        return queue switch
        {
            MatchQueue.SoloDuo => new List<int> { SoloDuoQueueId },
            MatchQueue.Flex => new List<int> { FlexQueueId },
            _ => _normalQueueIds
        };
    }

    /// <summary>Type de partie correspondant à un identifiant Match-v5.</summary>
    /// <param name="queueId">L'identifiant de file chez Riot.</param>
    /// <returns>Le type de partie, ou <c>null</c> pour un mode non pris en charge (ARAM, Arena…).</returns>
    public static MatchQueue? FromQueueId(int queueId)
    {
        return queueId switch
        {
            SoloDuoQueueId => MatchQueue.SoloDuo,
            FlexQueueId => MatchQueue.Flex,
            _ => _normalQueueIds.Contains(queueId) ? MatchQueue.Normal : null
        };
    }

    /// <summary>Rôle correspondant à une position Riot.</summary>
    /// <param name="position">La position (ex. <c>MIDDLE</c>, <c>UTILITY</c>).</param>
    /// <returns>Le rôle, ou <c>null</c> si la position est vide ou inconnue.</returns>
    public static LaneRole? FromPosition(string position)
    {
        return position switch
        {
            "TOP" => LaneRole.Top,
            "JUNGLE" => LaneRole.Jungle,
            "MIDDLE" => LaneRole.Mid,
            "BOTTOM" => LaneRole.Adc,
            "UTILITY" => LaneRole.Support,
            _ => null
        };
    }

    /// <summary>File correspondant à un type de classement League-v4.</summary>
    /// <param name="queueType">Le type renvoyé par Riot (ex. <c>RANKED_SOLO_5x5</c>).</param>
    /// <returns>La file, ou <c>null</c> pour une file qui n'est pas suivie (ex. TFT).</returns>
    public static RankedQueue? FromQueueType(string queueType)
    {
        return queueType switch
        {
            "RANKED_SOLO_5x5" => RankedQueue.SoloDuo,
            "RANKED_FLEX_SR" => RankedQueue.Flex,
            _ => null
        };
    }
}
