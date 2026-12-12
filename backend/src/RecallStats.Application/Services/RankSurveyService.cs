using Microsoft.Extensions.Logging;
using RecallStats.Application.Common;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Domain.Entities;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Services;

/// <summary>Relève le rang de tous les joueurs suivis, sans qu'aucune application soit ouverte.</summary>
public class RankSurveyService : IRankSurveyService
{
    private readonly ITrackedAccountRepository _trackedAccounts;
    private readonly IPlayerStatsService _playerStats;
    private readonly IRiotAccountClient _riotAccounts;
    private readonly ILogger<RankSurveyService> _logger;

    /// <summary>Initialise le service avec les joueurs suivis, le relevé d'un joueur et la recherche de comptes.</summary>
    /// <param name="trackedAccounts">Le stockage des joueurs suivis.</param>
    /// <param name="playerStats">Le relevé du rang d'un joueur.</param>
    /// <param name="riotAccounts">La recherche de comptes chez Riot.</param>
    /// <param name="logger">Le journal.</param>
    public RankSurveyService(
        ITrackedAccountRepository trackedAccounts,
        IPlayerStatsService playerStats,
        IRiotAccountClient riotAccounts,
        ILogger<RankSurveyService> logger)
    {
        _trackedAccounts = trackedAccounts;
        _playerStats = playerStats;
        _riotAccounts = riotAccounts;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<int> SurveyAllAsync(CancellationToken ct)
    {
        int surveyed = 0;
        foreach (TrackedAccount account in await _trackedAccounts.GetAllAsync(ct))
        {
            try
            {
                await SurveyAsync(account, ct);
                surveyed++;
            }
            catch (ExternalServiceUnavailableException ex)
            {
                // L'état connu n'a pas changé : la prochaine vérification verra la même différence, rien n'est perdu.
                _logger.LogWarning(ex, "Rang de {RiotId} non relevé : Riot ne répond pas", account.RiotId);
            }
        }

        return surveyed;
    }

    private async Task SurveyAsync(TrackedAccount account, CancellationToken ct)
    {
        try
        {
            await _playerStats.SurveyAsync(account, ct);
        }
        catch (ExternalServiceUnavailableException)
        {
            // Riot chiffre les PUUID selon la clé : après un changement de clé, il refuse tous ceux que l'on connaît.
            // Le Riot ID, lui, permet de retrouver le joueur ; en cas de vraie panne, cette recherche échoue aussi.
            RiotAccountDto? found = await _riotAccounts.FindLeagueAccountAsync(account.GameName, account.TagLine, account.Region, ct);
            if (found is null || found.Puuid == account.Puuid)
            {
                throw;
            }

            await _trackedAccounts.ChangePuuidAsync(account.Puuid, found.Puuid, ct);
            _logger.LogInformation("Nouvel identifiant Riot pour {RiotId} : son historique est conservé", account.RiotId);
            account.Puuid = found.Puuid;
            await _playerStats.SurveyAsync(account, ct);
        }
    }
}
