using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Lit une seule fois chaque partie Solo/Duo des joueurs Master et plus, et la garde pour chacun d'eux.</summary>
public class MasterSweepService : IMasterSweepService
{
    // Les joueurs rejouent : leurs listes sont revues chaque jour, pour ne lire que les nouvelles parties.
    private static readonly TimeSpan _readLifetime = TimeSpan.FromDays(1);

    // Le classement change une fois par jour au plus : une heure suffit pour voir les nouveaux Master.
    private static readonly TimeSpan _mastersLifetime = TimeSpan.FromHours(1);

    private readonly MasterSweeps _sweeps;
    private readonly ITopPlayerRepository _players;
    private readonly ITopPlayerMatchRepository _matches;
    private readonly IRiotTopPlayerClient _riot;
    private readonly IRiotCallBudget _budget;
    private readonly IPatchCatalog _patches;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec les lectures en cours, ses stockages et l'accès à Riot.</summary>
    /// <param name="sweeps">Les lectures en cours.</param>
    /// <param name="players">Les joueurs recensés.</param>
    /// <param name="matches">Les parties déjà lues.</param>
    /// <param name="riot">La lecture des parties.</param>
    /// <param name="budget">Les appels encore disponibles.</param>
    /// <param name="patches">Les patchs du jeu.</param>
    /// <param name="timeProvider">L'horloge.</param>
    public MasterSweepService(
        MasterSweeps sweeps,
        ITopPlayerRepository players,
        ITopPlayerMatchRepository matches,
        IRiotTopPlayerClient riot,
        IRiotCallBudget budget,
        IPatchCatalog patches,
        TimeProvider timeProvider)
    {
        _sweeps = sweeps;
        _players = players;
        _matches = matches;
        _riot = riot;
        _budget = budget;
        _patches = patches;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<bool> SweepNextAsync(string region, CancellationToken ct)
    {
        if (!_budget.CanSweepMatches(region))
        {
            return false;
        }

        IReadOnlyList<string> patches = await _patches.GetRecentAsync(TopPlayerRules.PatchCount, ct);
        if (patches.Count == 0)
        {
            return false;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        MasterSweep sweep = _sweeps.For(region);
        if (sweep.MustReadMasters(now, _mastersLifetime))
        {
            sweep.SetMasters(await _players.GetMasterPuuidsAsync(region, ct), now);
        }

        // Sans joueur Master connu, une partie lue ne garderait personne et ne serait plus jamais relue.
        if (sweep.KnowsNoMaster)
        {
            return false;
        }

        if (sweep.Player is null)
        {
            TopPlayer? player = await _players.GetNextToReadAsync(region, now - _readLifetime, ct);
            if (player is null)
            {
                return false;
            }

            IReadOnlyList<string> ids = await _riot.GetMatchIdsAsync(player.Puuid, region, MatchQueue.SoloDuo, now - TopPlayerRules.MatchPeriod, now, ct);
            sweep.Start(player, await _matches.GetUnsweptAsync(ids, ct));
            await FinishIfDoneAsync(sweep, now, ct);
            return true;
        }

        string matchId = sweep.Next;
        IReadOnlyList<RiotMatchPlayerDto> players = await _riot.GetMatchPlayersAsync(matchId, region, ct);
        sweep.Skip();
        RiotMatchPlayerDto? first = players.FirstOrDefault();
        if (first is not null && !patches.Contains(first.Patch))
        {
            sweep.Close();
        }
        else if (first is not null)
        {
            SweptMatch swept = new SweptMatch { MatchId = matchId, Region = region, Patch = first.Patch };
            List<TopPlayerMatch> games = players.Where(p => sweep.IsMaster(p.Puuid)).Select(p => ToEntity(p, matchId, region)).ToList();
            await _matches.AddSweptAsync(swept, games, ct);
        }

        await FinishIfDoneAsync(sweep, now, ct);
        return true;
    }

    private async Task FinishIfDoneAsync(MasterSweep sweep, DateTimeOffset now, CancellationToken ct)
    {
        if (sweep.HasPending || sweep.Player is null)
        {
            return;
        }

        await _players.SetMatchesReadAsync(sweep.Player.Id, now, ct);
        sweep.Finish();
    }

    private static TopPlayerMatch ToEntity(RiotMatchPlayerDto player, string matchId, string region)
    {
        return new TopPlayerMatch
        {
            MatchId = matchId,
            Puuid = player.Puuid,
            Region = region,
            Patch = player.Patch,
            Win = player.Win,
            IsRemake = player.IsRemake,
            Role = player.Role,
            ChampionName = player.ChampionName,
            OpponentChampionName = player.OpponentChampionName,
            IsMasterGame = true
        };
    }
}
