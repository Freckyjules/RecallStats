using RecallStats.Application.Common;
using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.LiveGame;
using RecallStats.Application.MatchupNotes;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Débrief de la partie qui vient de se terminer : résumé, notes de chaque phase et point clé à retenir.</summary>
public class DebriefService : IDebriefService
{
    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IGameDebriefRepository _debriefs;
    private readonly IMatchupNoteRepository _notes;
    private readonly IPlayedMatchRepository _matches;
    private readonly IRankSnapshotRepository _snapshots;
    private readonly IRiotStatsClient _riot;
    private readonly IChampionCatalog _champions;
    private readonly LiveGameTracker _tracker;

    /// <summary>Initialise le service avec ses dépendances.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="debriefs">Les débriefs enregistrés.</param>
    /// <param name="notes">Les notes de matchup, où va le point clé.</param>
    /// <param name="matches">Les parties enregistrées.</param>
    /// <param name="snapshots">Les relevés de rang, pour les LP de la partie.</param>
    /// <param name="riot">Le client Riot, pour relire une partie sans détail.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="tracker">Les parties suivies en direct, pour l'adversaire choisi à la main.</param>
    public DebriefService(
        IRequestedPlayer requestedPlayer,
        IGameDebriefRepository debriefs,
        IMatchupNoteRepository notes,
        IPlayedMatchRepository matches,
        IRankSnapshotRepository snapshots,
        IRiotStatsClient riot,
        IChampionCatalog champions,
        LiveGameTracker tracker)
    {
        _requestedPlayer = requestedPlayer;
        _debriefs = debriefs;
        _notes = notes;
        _matches = matches;
        _snapshots = snapshots;
        _riot = riot;
        _champions = champions;
        _tracker = tracker;
    }

    /// <inheritdoc />
    public async Task<Result<DebriefDto>> GetAsync(string matchId, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        PlayedMatch? match = await _matches.FindAsync(account.Puuid, matchId, ct);
        if (match is null)
        {
            return DebriefErrors.MatchNotFound;
        }

        string opponentName = OpponentOf(account, match);
        if (match.Role is not LaneRole role || opponentName.Length == 0)
        {
            return DebriefErrors.UnknownMatchup;
        }

        await CompleteDetailsAsync(account, match, ct);
        GameDebrief? saved = await _debriefs.FindAsync(account.Puuid, match.MatchId, ct);
        ChampionDto champion = await _champions.GetAsync(match.ChampionName, ct);
        ChampionDto opponent = await _champions.GetAsync(opponentName, ct);
        List<DebriefCriterionDto> criteria = DebriefCriteria.Describe();

        // La partie débriefée n'est pas l'une des précédentes, même une fois enregistrée.
        List<GameDebrief> previous = (await _debriefs.GetMatchupAsync(account.Puuid, champion.Id, opponent.Id, role, ct))
            .Where(d => d.MatchId != match.MatchId)
            .ToList();
        LaneDuelDto? duel = await ReadDuelAsync(account, match, opponentName, ct);
        if (duel is not null)
        {
            DebriefSuggestions.Fill(criteria, duel, match.Details, opponent.Name);
        }

        return new DebriefDto
        {
            Game = new DebriefGameDto
            {
                MatchId = match.MatchId,
                GameEndAt = match.GameEndAt,
                QueueLabel = PlayedMatches.QueueLabel(match.Queue),
                Champion = champion,
                Opponent = opponent,
                Role = role,
                RoleLabel = RoleLabels.Of(role),
                Win = match.Win,
                Kills = match.Details?.Kills,
                Deaths = match.Details?.Deaths,
                Assists = match.Details?.Assists,
                CreepScore = match.Details?.CreepScore,
                OpponentCreepScore = match.Details?.Opponent?.CreepScore,
                DurationSeconds = match.Details?.DurationSeconds,
                LeaguePointsChange = await LeaguePointsChangeAsync(account.Puuid, match, ct)
            },
            IsSaved = saved is not null,
            SavedRatings = saved is null ? null : DebriefRatingScale.ToDto(saved.Ratings),
            Criteria = criteria,
            History = DebriefHistory.Of(previous),
            Previous = await PreviousAsync(account.Puuid, previous, ct)
        };
    }

    /// <inheritdoc />
    public async Task<Result> SaveAsync(SaveDebriefRequestDto request, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        string keyPoint = NoteTexts.Clean(request.KeyPoint);
        DebriefRatings ratings = DebriefRatingScale.ToEntity(request.Ratings);
        if (!DebriefRatingScale.IsValid(ratings))
        {
            return DebriefErrors.InvalidRating;
        }

        if (keyPoint.Length == 0 && !DebriefRatingScale.HasAny(ratings))
        {
            return DebriefErrors.Empty;
        }

        PlayedMatch? match = await _matches.FindAsync(account.Puuid, request.MatchId, ct);
        if (match is null)
        {
            return DebriefErrors.MatchNotFound;
        }

        string opponentName = OpponentOf(account, match);
        if (match.Role is not LaneRole role || opponentName.Length == 0)
        {
            return DebriefErrors.UnknownMatchup;
        }

        if (await _debriefs.FindAsync(account.Puuid, match.MatchId, ct) is not null)
        {
            return DebriefErrors.AlreadySaved;
        }

        string championId = (await _champions.GetAsync(match.ChampionName, ct)).Id;
        string opponentId = (await _champions.GetAsync(opponentName, ct)).Id;
        await _debriefs.AddAsync(new GameDebrief
        {
            Puuid = account.Puuid,
            MatchId = match.MatchId,
            ChampionId = championId,
            OpponentId = opponentId,
            Role = role,
            OccurredAt = match.GameEndAt,
            Win = match.Win,
            Ratings = ratings
        }, ct);

        // Le point clé devient une note du matchup : il revient pendant la partie suivante contre ce champion.
        IReadOnlyList<MatchupNote> existing = await _notes.GetByMatchesAsync(account.Puuid, new List<string> { match.MatchId }, ct);
        if (keyPoint.Length > 0 && existing.Count == 0)
        {
            await _notes.AddAsync(new MatchupNote
            {
                Puuid = account.Puuid,
                ChampionId = championId,
                OpponentId = opponentId,
                Role = role,
                Text = keyPoint,
                OccurredAt = match.GameEndAt,
                MatchId = match.MatchId,
                Win = match.Win
            }, ct);
        }

        if (_tracker.Ended(account.Puuid) is TrackedLiveGame ended && match.GameEndAt > ended.StartedAt)
        {
            _tracker.DismissEnded(account.Puuid);
        }

        return Result.Success();
    }

    // L'adversaire corrigé à la main pendant la partie l'emporte sur celui que Riot a déduit des rôles.
    private string OpponentOf(TrackedAccount account, PlayedMatch match)
    {
        TrackedLiveGame? ended = _tracker.Ended(account.Puuid);
        bool isEnded = ended is not null
            && match.GameEndAt > ended.StartedAt
            && string.Equals(ended.ChampionId, match.ChampionName, StringComparison.OrdinalIgnoreCase);
        return isEnded && ended?.ChosenOpponentId is string chosen ? chosen : match.OpponentChampionName;
    }

    // Une partie lue avant qu'on garde son détail est relue chez Riot ; sans réponse, le résumé s'en passe.
    private async Task CompleteDetailsAsync(TrackedAccount account, PlayedMatch match, CancellationToken ct)
    {
        if (match.Details is not null)
        {
            return;
        }

        try
        {
            RiotMatchDto? read = await _riot.GetMatchAsync(match.MatchId, account.Puuid, account.Region, ct);
            if (read?.Details is not null)
            {
                match.Details = read.Details;
                await _matches.SetDetailsAsync(account.Puuid, match.MatchId, read.Details, ct);
            }
        }
        catch (ExternalServiceUnavailableException)
        {
            // Riot ne répond pas : le résumé s'affiche sans le score ni les CS.
        }
    }

    // Sans le déroulé de la partie, aucune note n'est proposée : le joueur note seul.
    private async Task<LaneDuelDto?> ReadDuelAsync(TrackedAccount account, PlayedMatch match, string opponentName, CancellationToken ct)
    {
        try
        {
            return await _riot.GetLaneDuelAsync(match.MatchId, account.Puuid, opponentName, account.Region, ct);
        }
        catch (ExternalServiceUnavailableException)
        {
            return null;
        }
    }

    private async Task<int?> LeaguePointsChangeAsync(string puuid, PlayedMatch match, CancellationToken ct)
    {
        if (PlayedMatches.ToRankedQueue(match.Queue) is not RankedQueue queue)
        {
            return null;
        }

        IReadOnlyList<PlayedMatch> played = await _matches.GetAsync(puuid, match.Queue, DateTimeOffset.MinValue, DateTimeOffset.MaxValue, ct);
        IReadOnlyList<RankSnapshot> snapshots = await _snapshots.GetAsync(puuid, queue, null, null, ct);
        return LeaguePointsChanges.ByMatch(played, snapshots).TryGetValue(match.MatchId, out int change) ? change : null;
    }

    private async Task<List<PreviousDebriefDto>> PreviousAsync(string puuid, List<GameDebrief> debriefs, CancellationToken ct)
    {
        List<string> ids = debriefs.Select(d => d.MatchId).ToList();
        Dictionary<string, string> keyPoints = (await _notes.GetByMatchesAsync(puuid, ids, ct))
            .Where(n => n.MatchId is not null)
            .ToDictionary(n => n.MatchId!, n => n.Text);
        List<PreviousDebriefDto> previous = new List<PreviousDebriefDto>();
        foreach (GameDebrief debrief in debriefs)
        {
            MatchDetails? details = (await _matches.FindAsync(puuid, debrief.MatchId, ct))?.Details;
            previous.Add(new PreviousDebriefDto
            {
                MatchId = debrief.MatchId,
                GameEndAt = debrief.OccurredAt,
                Win = debrief.Win,
                Score = details is null ? null : $"{details.Kills} / {details.Deaths} / {details.Assists}",
                KeyPoint = keyPoints.TryGetValue(debrief.MatchId, out string? text) ? text : null,
                Ratings = DebriefRatingScale.ToDto(debrief.Ratings)
            });
        }

        return previous;
    }
}
