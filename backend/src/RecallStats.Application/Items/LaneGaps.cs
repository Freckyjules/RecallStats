using RecallStats.Application.Dtos;

namespace RecallStats.Application.Items;

/// <summary>Écart de CS entre le joueur et son adversaire de lane, tiré du déroulé de la partie.</summary>
public static class LaneGaps
{
    /// <summary>Minute de fin de la phase de lane, où l'écart est relevé.</summary>
    public const int LaneEndMinute = 15;

    /// <summary>Écart de CS à 15 min.</summary>
    /// <param name="duel">Le duel de lane.</param>
    /// <returns>L'écart, ou <c>null</c> si la partie s'est arrêtée avant 15 min.</returns>
    public static int? At15(LaneDuelDto duel)
    {
        LaneDuelFrameDto? frame = duel.Frames.FirstOrDefault(f => f.Minute == LaneEndMinute);
        return frame is null ? null : frame.PlayerCreepScore - frame.OpponentCreepScore;
    }
}
