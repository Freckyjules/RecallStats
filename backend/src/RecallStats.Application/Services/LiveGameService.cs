using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.LiveGame;
using RecallStats.Application.TrackedAccounts;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Cas d'usage de la partie en cours : détection au lancement, changement de compte, fin de partie.</summary>
public class LiveGameService : ILiveGameService
{
    private readonly ITrackedAccountRepository _trackedAccounts;
    private readonly ILiveClient _liveClient;
    private readonly IChampionCatalog _champions;
    private readonly IMatchupService _matchups;
    private readonly LiveGameTracker _tracker;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec le compte suivi, l'accès au jeu, les champions, les matchups et la mémoire de la partie.</summary>
    /// <param name="trackedAccounts">Le stockage du compte suivi.</param>
    /// <param name="liveClient">La lecture de la partie ouverte dans le jeu.</param>
    /// <param name="champions">La liste des champions.</param>
    /// <param name="matchups">La description des matchups.</param>
    /// <param name="tracker">La mémoire partagée de la partie.</param>
    /// <param name="timeProvider">L'horloge.</param>
    public LiveGameService(
        ITrackedAccountRepository trackedAccounts,
        ILiveClient liveClient,
        IChampionCatalog champions,
        IMatchupService matchups,
        LiveGameTracker tracker,
        TimeProvider timeProvider)
    {
        _trackedAccounts = trackedAccounts;
        _liveClient = liveClient;
        _champions = champions;
        _matchups = matchups;
        _tracker = tracker;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<Result<LiveGameDto>> GetAsync(CancellationToken ct)
    {
        TrackedAccount? account = await _trackedAccounts.GetAsync(ct);
        if (account is null)
        {
            return TrackedAccountErrors.NoneTracked;
        }

        LiveClientGameDto? game = await _liveClient.GetGameAsync(ct);
        DateTimeOffset now = _timeProvider.GetUtcNow();

        // Sans joueur actif, c'est une partie regardée (spectateur, replay) : rien à suivre.
        if (game is null || string.IsNullOrEmpty(game.ActiveRiotId) || LiveGameModes.IsIgnored(game.GameMode))
        {
            TrackedLiveGame? current = _tracker.ObserveNothing(now);
            return current?.Puuid == account.Puuid ? await BuildInGameAsync(current, ct) : await BuildWaitingAsync(account, ct);
        }

        LiveClientPlayerDto? me = game.Players.FirstOrDefault(p => SameRiotId(p.RiotId, game.ActiveRiotId));
        string championId = me?.ChampionId ?? string.Empty;
        if (!SameRiotId(game.ActiveRiotId, account.RiotId))
        {
            _tracker.Clear();
            return new LiveGameDto { Status = LiveGameStatus.OtherAccount, OtherRiotId = game.ActiveRiotId, Champion = await _champions.GetAsync(championId, ct) };
        }

        if (!LiveGameModes.IsSupported(game.GameMode))
        {
            _tracker.Clear();
            return new LiveGameDto { Status = LiveGameStatus.UnsupportedMode, Champion = await _champions.GetAsync(championId, ct) };
        }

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
        TrackedAccount? account = await _trackedAccounts.GetAsync(ct);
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
    public void DismissNotePrompt() => _tracker.DismissEnded();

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
        }

        return dto;
    }

    private async Task<LiveGameDto> BuildWaitingAsync(TrackedAccount account, CancellationToken ct)
    {
        LiveGameDto waiting = new LiveGameDto();
        TrackedLiveGame? ended = _tracker.Ended(account.Puuid);
        if (ended is not null)
        {
            waiting.NotePrompt = new NotePromptDto { Champion = await _champions.GetAsync(ended.ChampionId, ct), GameStartedAt = ended.StartedAt };
        }

        return waiting;
    }

    private static bool SameRiotId(string? first, string? second) => string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
}
