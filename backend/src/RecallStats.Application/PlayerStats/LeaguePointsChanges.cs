using RecallStats.Domain.Entities;

namespace RecallStats.Application.PlayerStats;

/// <summary>LP gagnés ou perdus par partie, déduits des relevés de rang : Riot ne les donne pas.</summary>
public static class LeaguePointsChanges
{
    /// <summary>Calcule le gain ou la perte de chaque partie d'une file.</summary>
    /// <param name="matches">Toutes les parties de la file, remakes compris.</param>
    /// <param name="snapshots">Tous les relevés de rang de la file.</param>
    /// <returns>Les LP par identifiant de partie ; une partie dont le rang n'a pas été relevé juste avant et juste après est absente.</returns>
    public static IReadOnlyDictionary<string, int> ByMatch(IReadOnlyList<PlayedMatch> matches, IReadOnlyList<RankSnapshot> snapshots)
    {
        List<PlayedMatch> played = matches.Where(m => !m.IsRemake).OrderBy(m => m.GameEndAt).ToList();
        Dictionary<string, DateTimeOffset> ends = played.ToDictionary(m => m.MatchId, m => m.GameEndAt);
        List<(DateTimeOffset At, int Score)> ranks = snapshots
            .Select(s => (At: RecordedAt(s, ends), Score: RankScores.Score(s.Tier, s.Division, s.LeaguePoints)))
            .OrderBy(r => r.At)
            .ToList();

        Dictionary<string, int> changes = new Dictionary<string, int>();
        int next = 0;
        int? before = null;
        for (int i = 0; i < played.Count; i++)
        {
            PlayedMatch match = played[i];
            DateTimeOffset? following = i + 1 < played.Count ? played[i + 1].GameEndAt : null;

            // Dernier rang connu depuis la partie précédente : une perte par inactivité entre les deux ne compte pas pour celle-ci.
            while (next < ranks.Count && ranks[next].At < match.GameEndAt)
            {
                before = ranks[next].Score;
                next++;
            }

            bool isRecordedAfter = next < ranks.Count && (following is null || ranks[next].At < following);
            if (isRecordedAfter && before is not null && IsPossible(match.Win, ranks[next].Score - before.Value))
            {
                changes[match.MatchId] = ranks[next].Score - before.Value;
            }

            // Sans relevé après cette partie, le rang d'avant la suivante est inconnu.
            before = null;
        }

        return changes;
    }

    // Un relevé importé porte parfois une heure un peu avant la fin de sa partie : il ne peut pourtant dater que d'après.
    private static DateTimeOffset RecordedAt(RankSnapshot snapshot, Dictionary<string, DateTimeOffset> ends)
    {
        DateTimeOffset end = snapshot.MatchId is null ? DateTimeOffset.MinValue : ends.GetValueOrDefault(snapshot.MatchId);
        return end > snapshot.RecordedAt ? end : snapshot.RecordedAt;
    }

    // Un écart dans le mauvais sens vient d'un trou dans les relevés ; une défaite à 0 LP, elle, peut ne rien coûter.
    private static bool IsPossible(bool win, int change) => win ? change > 0 : change <= 0;
}
