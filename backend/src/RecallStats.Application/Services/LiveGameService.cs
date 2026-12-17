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

/// <summary>Cas d'usage de la partie en cours : détection au lancement, changement de compte, fin de partie.</summary>
public class LiveGameService : ILiveGameService
{
    private const int RecentNotesCount = 5;

    private readonly IRequestedPlayer _requestedPlayer;
    private readonly IChampionCatalog _champions;
    private readonly IMatchupService _matchups;
    private readonly IPlayedMatchRepository _matches;
    private readonly IMatchupNoteRepository _notes;
    private readonly LiveGameTracker _tracker;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec le compte suivi, les champions, les matchups et la mémoire de la partie.</summary>
    /// <param name="requestedPlayer">Le joueur affiché par l'appareil.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="matchups">La description des matchups.</param>
    /// <param name="matches">Les parties déjà lues, où retrouver celle qui vient de se terminer.</param>
    /// <param name="notes">Les notes de matchup.</param>
    /// <param name="tracker">La mémoire partagée de la partie.</param>
    /// <param name="timeProvider">L'horloge.</param>
    public LiveGameService(
        IRequestedPlayer requestedPlayer,
        IChampionCatalog champions,
        IMatchupService matchups,
        IPlayedMatchRepository matches,
        IMatchupNoteRepository notes,
        LiveGameTracker tracker,
        TimeProvider timeProvider)
    {
        _requestedPlayer = requestedPlayer;
        _champions = champions;
        _matchups = matchups;
        _matches = matches;
        _notes = notes;
        _tracker = tracker;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<LiveGameDto>> GetAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        return account is null ? TrackedAccountErrors.NoneTracked : await DescribeAsync(account, ct);
    }

    /// <inheritdoc />
    public async Task<Result<LiveGameDto>> ObserveAsync(LiveClientGameDto game, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        // Sans joueur actif, c'est une partie regardée (spectateur, replay) : rien à suivre.
        if (string.IsNullOrEmpty(game.ActiveRiotId) || LiveGameModes.IsIgnored(game.GameMode))
        {
            return await DescribeAsync(account, ct);
        }

        LiveClientPlayerDto? me = game.Players.FirstOrDefault(p => SameRiotId(p.RiotId, game.ActiveRiotId));
        string championId = me?.ChampionId ?? string.Empty;
        if (!SameRiotId(game.ActiveRiotId, account.RiotId))
        {
            // Le compte affiché joue peut-être ailleurs, sur un autre PC : sa partie n'est pas touchée.
            return new LiveGameDto { Status = LiveGameStatus.OtherAccount, OtherRiotId = game.ActiveRiotId, Champion = await _champions.GetAsync(championId, ct) };
        }

        if (!LiveGameModes.IsSupported(game.GameMode))
        {
            _tracker.Clear(account.Puuid);
            return new LiveGameDto { Status = LiveGameStatus.UnsupportedMode, Champion = await _champions.GetAsync(championId, ct) };
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        TrackedLiveGame observed = new TrackedLiveGame
        {
            Puuid = account.Puuid,
            ChampionId = championId,
            Role = me?.Role,
            StartedAt = now.AddSeconds(-game.GameTimeSeconds),
            Enemies = game.Players.Where(p => p.Team != me?.Team).ToList()
        };
        TrackedLiveGame tracked = _tracker.Observe(observed, now);
        return await BuildInGameAsync(tracked, ct);
    }

    /// <inheritdoc />
    public async Task<Result<LiveGameDto>> ChooseOpponentAsync(ChooseOpponentRequestDto request, CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        Error error = Error.None;
        bool isInGame = _tracker.Update(account.Puuid, game =>
        {
            LiveClientPlayerDto? enemy = game.Enemies.FirstOrDefault(e => string.Equals(e.ChampionId, request.ChampionId, StringComparison.OrdinalIgnoreCase));
            LaneRole? role = game.Role ?? request.Role ?? enemy?.Role;
            error = enemy is null ? LiveGameErrors.UnknownOpponent : role is null ? LiveGameErrors.MissingRole : Error.None;
            if (error == Error.None)
            {
                game.ChosenOpponentId = enemy?.ChampionId;
                game.Role = role;
            }
        });

        if (!isInGame)
        {
            return LiveGameErrors.NotInGame;
        }

        return error != Error.None ? error : await GetAsync(ct);
    }

    /// <inheritdoc />
    public async Task DismissNotePromptAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _requestedPlayer.GetAsync(ct);
        if (account is not null)
        {
            _tracker.DismissEnded(account.Puuid);
        }
    }

    private async Task<LiveGameDto> DescribeAsync(TrackedAccount account, CancellationToken ct)
    {
        TrackedLiveGame? current = _tracker.ObserveNothing(account.Puuid, _timeProvider.GetUtcNow());
        return current is not null ? await BuildInGameAsync(current, ct) : await BuildWaitingAsync(account, ct);
    }

    private async Task<LiveGameDto> BuildInGameAsync(TrackedLiveGame game, CancellationToken ct)
    {
        LiveGameDto dto = new LiveGameDto
        {
            Status = LiveGameStatus.InGame,
            Champion = await _champions.GetAsync(game.ChampionId, ct),
            NeedsRole = game.Role is null
        };
        foreach (LiveClientPlayerDto enemy in game.Enemies)
        {
            dto.Enemies.Add(await _champions.GetAsync(enemy.ChampionId, ct));
        }

        // Par défaut, l'adversaire est l'ennemi du même rôle ; en botlane aussi, seul l'adversaire direct compte.
        string? opponentId = game.ChosenOpponentId ?? game.Enemies.FirstOrDefault(e => e.Role is not null && e.Role == game.Role)?.ChampionId;
        if (opponentId is not null && game.Role is LaneRole role)
        {
            dto.Matchup = await _matchups.DescribeAsync(game.Puuid, game.ChampionId, opponentId, role, ct);
            IReadOnlyList<MatchupNote> notes = await _notes.GetMatchupAsync(game.Puuid, game.ChampionId, opponentId, role, ct);
            dto.NotesCount = notes.Count;
            dto.RecentNotes = notes.Take(RecentNotesCount).Select(n => NoteTexts.ToLiveDto(n, _timeProvider)).ToList();
        }

        return dto;
    }

    private async Task<LiveGameDto> BuildWaitingAsync(TrackedAccount account, CancellationToken ct)
    {
        LiveGameDto waiting = new LiveGameDto();
        TrackedLiveGame? ended = _tracker.Ended(account.Puuid);
        if (ended is not null)
        {
            waiting.NotePrompt = new NotePromptDto
            {
                Champion = await _champions.GetAsync(ended.ChampionId, ct),
                GameStartedAt = ended.StartedAt,
                Game = await FindPublishedGameAsync(ended, ct)
            };
        }

        return waiting;
    }

    // Le jeu ne donne ni le résultat ni l'identifiant : la partie est retrouvée dans l'historique une fois publiée par Riot.
    private async Task<RecentGameDto?> FindPublishedGameAsync(TrackedLiveGame ended, CancellationToken ct)
    {
        IReadOnlyList<PlayedMatch> recent = await _matches.GetRecentAsync(ended.Puuid, 1, ct);
        PlayedMatch? match = recent.FirstOrDefault(m => m.GameEndAt > ended.StartedAt && SameId(m.ChampionName, ended.ChampionId));
        if (match?.Role is not LaneRole role)
        {
            return null;
        }

        string opponentId = ended.ChosenOpponentId ?? match.OpponentChampionName;
        return await RecentGames.ToDtoAsync(match, opponentId, role, null, _champions, _timeProvider, ct);
    }

    private static bool SameId(string first, string second) => string.Equals(first, second, StringComparison.OrdinalIgnoreCase);

    private static bool SameRiotId(string? first, string? second) => string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
}
