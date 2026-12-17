using RecallStats.Application.Dtos;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Fabrique le déroulé d'un duel de lane tel que Riot le publierait.</summary>
/// <remarks>Le joueur gagne un niveau par minute : niveau 4 à 3 min, niveau 6 à 5 min.</remarks>
public static class LaneDuelBuilder
{
    /// <summary>Minute où le joueur atteint le niveau 4 : fin du début de lane.</summary>
    public const int EarlyEndMinute = 3;

    /// <summary>Minute où le joueur atteint le niveau 6.</summary>
    public const int SixMinute = 5;

    private const int CreepScorePerMinute = 8;

    /// <summary>Relevés minute par minute, CS à égalité jusqu'à une minute donnée, puis avec un écart.</summary>
    /// <param name="minutes">Durée de la partie.</param>
    /// <param name="gapMinute">Minute à partir de laquelle l'écart de CS s'applique.</param>
    /// <param name="gap">Écart de CS du joueur sur son adversaire.</param>
    /// <returns>Le duel, sans kill.</returns>
    public static LaneDuelDto Lane(int minutes, int gapMinute, int gap)
    {
        LaneDuelDto duel = new LaneDuelDto();
        for (int minute = 0; minute <= minutes; minute++)
        {
            int creepScore = minute * CreepScorePerMinute;
            duel.Frames.Add(new LaneDuelFrameDto
            {
                Minute = minute,
                PlayerLevel = Math.Min(18, minute + 1),
                PlayerCreepScore = creepScore,
                OpponentCreepScore = minute == gapMinute ? creepScore - gap : creepScore
            });
        }

        return duel;
    }

    /// <summary>Ajoute des kills entre le joueur et son adversaire, à quelques secondes d'écart.</summary>
    /// <param name="duel">Le duel.</param>
    /// <param name="fromSeconds">Moment du premier kill.</param>
    /// <param name="count">Nombre de kills.</param>
    /// <param name="byPlayer">Le joueur est le tueur.</param>
    /// <param name="isSolo">Personne n'a aidé.</param>
    public static void AddKills(LaneDuelDto duel, int fromSeconds, int count, bool byPlayer, bool isSolo)
    {
        for (int i = 0; i < count; i++)
        {
            duel.Kills.Add(new LaneDuelKillDto { AtSeconds = fromSeconds + i * 5, ByPlayer = byPlayer, IsSolo = isSolo });
        }
    }
}
