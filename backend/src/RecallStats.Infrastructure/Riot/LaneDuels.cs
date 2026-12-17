using RecallStats.Application.Dtos;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Tire d'une chronologie Riot le duel entre deux joueurs.</summary>
public static class LaneDuels
{
    private const string ChampionKill = "CHAMPION_KILL";

    /// <summary>Lit les relevés minute par minute et les kills entre le joueur et son adversaire.</summary>
    /// <param name="timeline">La chronologie de la partie.</param>
    /// <param name="playerId">Numéro du joueur dans la partie.</param>
    /// <param name="opponentId">Numéro de son adversaire.</param>
    /// <returns>Le duel.</returns>
    public static LaneDuelDto Read(RiotTimelineResponse timeline, int playerId, int opponentId)
    {
        LaneDuelDto duel = new LaneDuelDto();
        string me = playerId.ToString();
        string him = opponentId.ToString();
        foreach (RiotTimelineFrameResponse frame in timeline.Info.Frames)
        {
            if (frame.ParticipantFrames.TryGetValue(me, out RiotParticipantFrameResponse? mine)
                && frame.ParticipantFrames.TryGetValue(him, out RiotParticipantFrameResponse? his))
            {
                duel.Frames.Add(new LaneDuelFrameDto
                {
                    Minute = (int)(frame.Timestamp / 60_000),
                    PlayerLevel = mine.Level,
                    PlayerCreepScore = mine.MinionsKilled + mine.JungleMinionsKilled,
                    OpponentCreepScore = his.MinionsKilled + his.JungleMinionsKilled
                });
            }

            foreach (RiotTimelineEventResponse kill in frame.Events.Where(e => e.Type == ChampionKill))
            {
                bool byPlayer = kill.KillerId == playerId && kill.VictimId == opponentId;
                bool byOpponent = kill.KillerId == opponentId && kill.VictimId == playerId;
                if (byPlayer || byOpponent)
                {
                    duel.Kills.Add(new LaneDuelKillDto
                    {
                        AtSeconds = (int)(kill.Timestamp / 1000),
                        ByPlayer = byPlayer,
                        IsSolo = kill.AssistingParticipantIds is null || kill.AssistingParticipantIds.Count == 0
                    });
                }
            }
        }

        return duel;
    }
}
