using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Debriefs;

/// <summary>
/// Propose une note pour chaque critère d'après le déroulé de la partie.
/// Une phase de lane part de 3 : +1 par kill sur l'adversaire, −1 par mort contre lui, ±1 avec 5 CS d'écart ou plus en fin de phase.
/// </summary>
public static class DebriefSuggestions
{
    /// <summary>Fin de la phase de lane, où l'on compare aussi les CS pour la gestion des vagues.</summary>
    public const int LaneEndMinute = 15;

    /// <summary>Début de la fin de partie, où les objets sont complets.</summary>
    public const int ScalingMinute = 30;

    private const int Neutral = 3;
    private const int CreepScoreGap = 5;

    /// <summary>Complète chaque critère de sa note proposée et de sa raison.</summary>
    /// <param name="criteria">Les critères, dans l'ordre de l'écran.</param>
    /// <param name="duel">Le duel de lane lu chez Riot.</param>
    /// <param name="details">Le détail de la partie, pour la participation aux kills et la durée.</param>
    /// <param name="opponentName">Le nom du champion adverse, pour les raisons.</param>
    public static void Fill(List<DebriefCriterionDto> criteria, LaneDuelDto duel, MatchDetails? details, string opponentName)
    {
        int lastMinute = duel.Frames.Count == 0 ? 0 : duel.Frames[^1].Minute;
        int earlyEnd = FirstMinuteAtLevel(duel, 4) ?? Math.Min(LaneEndMinute, lastMinute);
        int preSixEnd = FirstMinuteAtLevel(duel, 6) ?? Math.Min(LaneEndMinute, lastMinute);
        int laneEnd = Math.Min(LaneEndMinute, lastMinute);
        int durationMinutes = details is null ? lastMinute : details.DurationSeconds / 60;

        foreach (DebriefCriterionDto criterion in criteria)
        {
            (int? suggestion, string? reason) = criterion.Key switch
            {
                DebriefCriteria.EarlyLane => Phase(duel, 0, earlyEnd, opponentName),
                DebriefCriteria.PreSix => Phase(duel, earlyEnd, preSixEnd, opponentName),
                DebriefCriteria.PostSix => Phase(duel, preSixEnd, Math.Max(laneEnd, preSixEnd), opponentName),
                DebriefCriteria.WaveManagement => Waves(duel, laneEnd),
                DebriefCriteria.AllIn => Duels(duel),
                DebriefCriteria.Teamfights => Teamfights(details),
                DebriefCriteria.Scaling => Scaling(duel, durationMinutes, opponentName),
                _ => (null, null)
            };
            criterion.Suggestion = suggestion;
            criterion.Reason = reason;
        }
    }

    private static (int?, string?) Phase(LaneDuelDto duel, int fromMinute, int toMinute, string opponentName)
    {
        int kills = duel.Kills.Count(k => k.ByPlayer && In(k, fromMinute, toMinute));
        int deaths = duel.Kills.Count(k => !k.ByPlayer && In(k, fromMinute, toMinute));
        int gap = GapAt(duel, toMinute);
        int bonus = gap >= CreepScoreGap ? 1 : gap <= -CreepScoreGap ? -1 : 0;
        return (Clamp(Neutral + kills - deaths + bonus), $"{FightText(kills, deaths, opponentName)}, {GapText(gap)}");
    }

    private static (int?, string?) Waves(LaneDuelDto duel, int minute)
    {
        int gap = GapAt(duel, minute);
        int rating = gap <= -20 ? 1 : gap <= -6 ? 2 : gap <= 5 ? 3 : gap <= 19 ? 4 : 5;
        return (rating, $"{Capitalize(GapText(gap))} à {minute} min");
    }

    private static (int?, string?) Duels(LaneDuelDto duel)
    {
        int kills = duel.Kills.Count(k => k.ByPlayer && k.IsSolo);
        int deaths = duel.Kills.Count(k => !k.ByPlayer && k.IsSolo);
        if (kills + deaths == 0)
        {
            return (null, "Aucun un contre un dans la partie");
        }

        return (Clamp(Neutral + kills - deaths), $"{Count(kills, "kill")} et {Count(deaths, "mort")} en un contre un");
    }

    private static (int?, string?) Teamfights(MatchDetails? details)
    {
        if (details is null)
        {
            return (null, null);
        }

        int share = details.KillParticipation;
        int rating = share < 30 ? 1 : share < 45 ? 2 : share < 60 ? 3 : share < 75 ? 4 : 5;
        return (rating, $"Participation aux kills : {share} %");
    }

    private static (int?, string?) Scaling(LaneDuelDto duel, int durationMinutes, string opponentName)
    {
        if (durationMinutes < ScalingMinute)
        {
            return (null, $"Partie terminée à {durationMinutes} min : pas de proposition");
        }

        int kills = duel.Kills.Count(k => k.ByPlayer && k.AtSeconds >= ScalingMinute * 60);
        int deaths = duel.Kills.Count(k => !k.ByPlayer && k.AtSeconds >= ScalingMinute * 60);
        return (Clamp(Neutral + kills - deaths), $"Après {ScalingMinute} min : {FightText(kills, deaths, opponentName)}");
    }

    private static int? FirstMinuteAtLevel(LaneDuelDto duel, int level) => duel.Frames.FirstOrDefault(f => f.PlayerLevel >= level)?.Minute;

    private static bool In(LaneDuelKillDto kill, int fromMinute, int toMinute) => kill.AtSeconds >= fromMinute * 60 && kill.AtSeconds < toMinute * 60;

    // Écart au dernier relevé avant la fin de la phase : la partie a pu s'arrêter plus tôt.
    private static int GapAt(LaneDuelDto duel, int minute)
    {
        LaneDuelFrameDto? frame = duel.Frames.LastOrDefault(f => f.Minute <= minute);
        return frame is null ? 0 : frame.PlayerCreepScore - frame.OpponentCreepScore;
    }

    private static string FightText(int kills, int deaths, string opponentName)
    {
        if (kills == 0 && deaths == 0)
        {
            return $"aucun kill ni mort face à {opponentName}";
        }

        List<string> parts = new List<string>();
        if (kills > 0)
        {
            parts.Add($"{Count(kills, "kill")} sur {opponentName}");
        }

        if (deaths > 0)
        {
            parts.Add(kills > 0 ? $"{Count(deaths, "mort")} face à lui" : $"{Count(deaths, "mort")} face à {opponentName}");
        }

        return string.Join(", ", parts);
    }

    private static string GapText(int gap)
    {
        return gap == 0 ? "CS à égalité" : gap > 0 ? $"{gap} CS d'avance" : $"{-gap} CS de retard";
    }

    private static string Count(int count, string word) => $"{count} {word}{(count > 1 ? "s" : string.Empty)}";

    private static string Capitalize(string text) => text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];

    private static int Clamp(int rating) => Math.Clamp(rating, 0, DebriefRatingScale.Max);
}
