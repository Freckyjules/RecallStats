using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Recense les joueurs Diamant I et plus, et leurs champions de prédilection : Riot ne donne pas la liste des spécialistes d'un champion.</summary>
public class TopPlayerSurveyService : ITopPlayerSurveyService
{
    private const int BatchSize = 20;

    private static readonly TimeSpan _ladderLifetime = TimeSpan.FromDays(1);
    private static readonly TimeSpan _emptyLadderDelay = TimeSpan.FromHours(1);
    private static readonly TimeSpan _specialtyLifetime = TimeSpan.FromDays(14);

    private readonly TopPlayerSearches _searches;
    private readonly ITopPlayerRepository _players;
    private readonly ITopPlayerMatchRepository _matches;
    private readonly IRiotTopPlayerClient _riot;
    private readonly IRiotCallBudget _budget;
    private readonly IPatchCatalog _patches;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initialise le service avec ses stockages, l'accès à Riot et l'horloge.</summary>
    /// <param name="searches">Le suivi partagé de la recherche.</param>
    /// <param name="players">Les joueurs connus.</param>
    /// <param name="matches">Les parties gardées, à nettoyer de temps en temps.</param>
    /// <param name="riot">La lecture des meilleurs joueurs.</param>
    /// <param name="budget">Les appels encore disponibles.</param>
    /// <param name="patches">Les patchs du jeu.</param>
    /// <param name="timeProvider">L'horloge.</param>
    public TopPlayerSurveyService(
        TopPlayerSearches searches,
        ITopPlayerRepository players,
        ITopPlayerMatchRepository matches,
        IRiotTopPlayerClient riot,
        IRiotCallBudget budget,
        IPatchCatalog patches,
        TimeProvider timeProvider)
    {
        _searches = searches;
        _players = players;
        _matches = matches;
        _riot = riot;
        _budget = budget;
        _patches = patches;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<bool> SurveyNextAsync(string region, CancellationToken ct)
    {
        if (!_budget.CanReadPlayers(region))
        {
            return false;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        DateTimeOffset? listedAt = await _players.GetLastListedAtAsync(region, ct);
        bool wasJustEmpty = now - _searches.EmptyLadderAt(region) < _emptyLadderDelay;
        if (!wasJustEmpty && (listedAt is null || now - listedAt >= _ladderLifetime))
        {
            await ReadLadderAsync(region, now, ct);
            return true;
        }

        List<TopPlayer> surveyed = new List<TopPlayer>();
        try
        {
            foreach (TopPlayer player in await _players.GetToSurveyAsync(region, now - _specialtyLifetime, BatchSize, ct))
            {
                if (!_budget.CanReadPlayers(region))
                {
                    break;
                }

                IReadOnlyList<RiotChampionMasteryDto> champions = await _riot.GetMostPlayedChampionsAsync(player.Puuid, region, TopPlayerRules.SpecialtyCount, ct);

                // Un champion délaissé depuis plus longtemps que la période utile n'a aucune partie à donner.
                player.SpecialtyKeys = champions.Where(c => now - c.LastPlayedAt < TopPlayerRules.MatchPeriod).Select(c => c.ChampionKey).ToList();
                player.SurveyedAt = now;
                surveyed.Add(player);
            }
        }
        finally
        {
            // Même si Riot lâche en route, ce qui est lu n'est pas redemandé.
            await _players.UpdateAsync(surveyed, CancellationToken.None);
        }

        return surveyed.Count > 0;
    }

    // Une page à la fois, pour rester sous la limite de Riot ; le classement n'est remplacé qu'une fois lu en entier.
    private async Task ReadLadderAsync(string region, DateTimeOffset now, CancellationToken ct)
    {
        TopPlayerLadder? ladder = _searches.FindLadder(region);
        if (ladder is null)
        {
            _searches.SetLadder(region, new TopPlayerLadder(await _riot.GetTopPlayersAsync(region, ct)));
            return;
        }

        IReadOnlyList<RiotTopPlayerDto> page = await _riot.GetDiamondPlayersAsync(region, ladder.NextPage, ct);
        if (page.Count > 0)
        {
            ladder.AddPage(page);
            return;
        }

        await ReplaceLadderAsync(region, ladder.Players, now, ct);
        _searches.SetLadder(region, null);
    }

    private async Task ReplaceLadderAsync(string region, IReadOnlyCollection<RiotTopPlayerDto> ladder, DateTimeOffset now, CancellationToken ct)
    {
        if (ladder.Count == 0)
        {
            // Au tout début d'une saison, personne n'est encore classé aussi haut : on garde les joueurs connus en attendant.
            _searches.ReportEmptyLadder(region, now);
            return;
        }

        List<TopPlayer> players = ladder
            .Select(p => new TopPlayer { Puuid = p.Puuid, Region = region, LeaguePoints = p.LeaguePoints, ListedAt = now, IsMaster = p.IsMaster })
            .ToList();
        await _players.ReplaceAsync(region, players, ct);

        IReadOnlyList<string> patches = await _patches.GetRecentAsync(TopPlayerRules.PatchCount, ct);
        if (patches.Count > 0)
        {
            await _matches.DeleteOtherPatchesAsync(patches, ct);
        }
    }
}
