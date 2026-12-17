using RecallStats.Application.Champions;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.LiveGame;
using RecallStats.Application.MatchupNotes;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage des notes de matchup : écrire, relire, modifier et supprimer.</summary>
public class MatchupNoteService : IMatchupNoteService
{
    private const int RecentGamesCount = 10;

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IMatchupNoteRepository _notes;
    private readonly IPlayedMatchRepository _matches;
    private readonly IGameDebriefRepository _debriefs;
    private readonly IChampionCatalog _champions;
    private readonly LiveGameTracker _tracker;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages, les champions, la partie terminée et l'horloge.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="notes">Les notes.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="debriefs">Les débriefs, pour le plaisir de jeu d'une note de partie.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="tracker">La mémoire de la partie terminée, dont la proposition disparaît une fois la note écrite.</param>
    /// <param name="timeProvider">L'horloge et le fuseau du joueur.</param>
    public MatchupNoteService(
        IRequestedPlayer requestedPlayer,
        IMatchupNoteRepository notes,
        IPlayedMatchRepository matches,
        IGameDebriefRepository debriefs,
        IChampionCatalog champions,
        LiveGameTracker tracker,
        TimeProvider timeProvider)
    {
        _requestedPlayer = requestedPlayer;
        _notes = notes;
        _matches = matches;
        _debriefs = debriefs;
        _champions = champions;
        _tracker = tracker;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MatchupNoteDto>>> GetAsync(MatchupQueryDto query, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        IReadOnlyList<MatchupNote> notes = await _notes.GetMatchupAsync(account.Puuid, query.ChampionId, query.OpponentId, query.Role, ct);
        List<MatchupNoteDto> shown = new List<MatchupNoteDto>();
        foreach (MatchupNote note in notes)
        {
            MatchupNoteDto dto = NoteTexts.ToDto(note, _timeProvider);

            // Une note écrite sur une partie reprend son score et le plaisir de jeu de son débrief.
            if (note.MatchId is string matchId)
            {
                MatchDetails? details = (await _matches.FindAsync(account.Puuid, matchId, ct))?.Details;
                dto.Score = details is null ? null : $"{details.Kills} / {details.Deaths} / {details.Assists}";
                dto.Enjoyment = (await _debriefs.FindAsync(account.Puuid, matchId, ct))?.Ratings.Enjoyment;
            }

            shown.Add(dto);
        }

        return shown;
    }

    /// <inheritdoc />
    public async Task<Result<MatchupNoteDto>> AddForMatchAsync(AddMatchNoteRequestDto request, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        string text = NoteTexts.Clean(request.Text);
        if (text.Length == 0)
        {
            return MatchupNoteErrors.Empty;
        }

        PlayedMatch? match = await _matches.FindAsync(account.Puuid, request.MatchId, ct);
        if (match is null)
        {
            return MatchupNoteErrors.MatchNotFound;
        }

        string opponentId = string.IsNullOrWhiteSpace(request.OpponentId) ? match.OpponentChampionName : request.OpponentId;
        if (match.Role is not LaneRole role || opponentId.Length == 0)
        {
            return MatchupNoteErrors.UnknownMatchup;
        }

        IReadOnlyList<MatchupNote> existing = await _notes.GetByMatchesAsync(account.Puuid, new List<string> { match.MatchId }, ct);
        if (existing.Count > 0)
        {
            return MatchupNoteErrors.AlreadyWritten;
        }

        MatchupNote note = new MatchupNote
        {
            Puuid = account.Puuid,
            ChampionId = (await _champions.GetAsync(match.ChampionName, ct)).Id,
            OpponentId = (await _champions.GetAsync(opponentId, ct)).Id,
            Role = role,
            Text = text,
            OccurredAt = match.GameEndAt,
            MatchId = match.MatchId,
            Win = match.Win
        };
        await _notes.AddAsync(note, ct);

        // Seule une note sur la partie qui vient de se terminer clôt la proposition.
        if (_tracker.Ended(account.Puuid) is TrackedLiveGame ended && match.GameEndAt > ended.StartedAt)
        {
            _tracker.DismissEnded(account.Puuid);
        }

        return NoteTexts.ToDto(note, _timeProvider);
    }

    /// <inheritdoc />
    public async Task<Result<MatchupNoteDto>> AddFreeAsync(AddFreeNoteRequestDto request, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        string text = NoteTexts.Clean(request.Text);
        if (text.Length == 0)
        {
            return MatchupNoteErrors.Empty;
        }

        if (!await ChampionRules.ExistAsync(_champions, ct, request.ChampionId, request.OpponentId))
        {
            return MatchupNoteErrors.UnknownChampion;
        }

        MatchupNote note = new MatchupNote
        {
            Puuid = account.Puuid,
            ChampionId = (await _champions.GetAsync(request.ChampionId, ct)).Id,
            OpponentId = (await _champions.GetAsync(request.OpponentId, ct)).Id,
            Role = request.Role,
            Text = text,
            OccurredAt = _timeProvider.GetUtcNow()
        };
        await _notes.AddAsync(note, ct);
        return NoteTexts.ToDto(note, _timeProvider);
    }

    /// <inheritdoc />
    public async Task<Result<MatchupNoteDto>> EditAsync(int id, EditNoteRequestDto request, CancellationToken ct)
    {
        Result<MatchupNote> found = await FindAsync(id, ct);
        if (found.IsFailure)
        {
            return found.Error;
        }

        string text = NoteTexts.Clean(request.Text);
        if (text.Length == 0)
        {
            return MatchupNoteErrors.Empty;
        }

        await _notes.UpdateTextAsync(id, text, ct);
        found.Value.Text = text;
        return NoteTexts.ToDto(found.Value, _timeProvider);
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int id, bool isConfirmed, CancellationToken ct)
    {
        Result<MatchupNote> found = await FindAsync(id, ct);
        if (found.IsFailure)
        {
            return found.Error;
        }

        if (!isConfirmed)
        {
            return MatchupNoteErrors.ConfirmationRequired;
        }

        await _notes.DeleteAsync(id, ct);
        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<RecentGameDto>>> GetRecentGamesAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        IReadOnlyList<PlayedMatch> matches = await _matches.GetRecentAsync(account.Puuid, RecentGamesCount, ct);
        IReadOnlyList<MatchupNote> notes = await _notes.GetByMatchesAsync(account.Puuid, matches.Select(m => m.MatchId).ToList(), ct);
        List<RecentGameDto> games = new List<RecentGameDto>();
        foreach (PlayedMatch match in matches)
        {
            MatchupNote? note = notes.FirstOrDefault(n => n.MatchId == match.MatchId);

            // L'adversaire de la note l'emporte : il a pu être corrigé à la main.
            string opponentId = note?.OpponentId ?? match.OpponentChampionName;
            games.Add(await RecentGames.ToDtoAsync(match, opponentId, match.Role ?? LaneRole.Top, note, _champions, _timeProvider, ct));
        }

        return games;
    }

    private async Task<Result<MatchupNote>> FindAsync(int id, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        MatchupNote? note = await _notes.FindAsync(account.Puuid, id, ct);
        return note is null ? MatchupNoteErrors.NotFound : note;
    }
}
