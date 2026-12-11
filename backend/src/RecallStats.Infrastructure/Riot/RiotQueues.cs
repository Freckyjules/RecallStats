using RecallStats.Domain.Enums;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Correspondance entre les files de l'application et leurs codes chez Riot.</summary>
public static class RiotQueues
{
    /// <summary>Identifiant Match-v5 de la classée Solo/Duo.</summary>
    public const int SoloDuoQueueId = 420;

    /// <summary>Identifiant Match-v5 de la classée Flex.</summary>
    public const int FlexQueueId = 440;

    /// <summary>Identifiant Match-v5 d'une file.</summary>
    /// <param name="queue">La file.</param>
    /// <returns>L'identifiant de file chez Riot.</returns>
    public static int QueueId(RankedQueue queue) => queue == RankedQueue.SoloDuo ? SoloDuoQueueId : FlexQueueId;

    /// <summary>File correspondant à un identifiant Match-v5.</summary>
    /// <param name="queueId">L'identifiant de file chez Riot.</param>
    /// <returns>La file, ou <c>null</c> pour une file non classée.</returns>
    public static RankedQueue? FromQueueId(int queueId)
    {
        return queueId switch
        {
            SoloDuoQueueId => RankedQueue.SoloDuo,
            FlexQueueId => RankedQueue.Flex,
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
