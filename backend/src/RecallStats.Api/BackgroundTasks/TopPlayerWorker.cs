using Microsoft.Extensions.Options;
using RecallStats.Application.Common;
using RecallStats.Application.Interfaces;
using RecallStats.Application.TopPlayers;

namespace RecallStats.Api.BackgroundTasks;

/// <summary>Tâche de fond qui recense les meilleurs joueurs, cherche les parties des spécialistes sur les matchups demandés, et lit toutes celles des joueurs Master et plus.</summary>
/// <remarks>Trois boucles par serveur, côte à côte, car Riot compte séparément les appels de chaque serveur, et ceux des joueurs et des parties.</remarks>
public class TopPlayerWorker : BackgroundService
{
    private static readonly TimeSpan _surveyPause = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan _searchPause = TimeSpan.FromSeconds(1);

    private readonly IServiceScopeFactory _scopes;
    private readonly TopPlayerOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<TopPlayerWorker> _logger;

    /// <summary>Initialise la tâche avec de quoi créer les services à chaque étape, sa configuration et l'horloge.</summary>
    /// <param name="scopes">La création des services, propres à chaque étape.</param>
    /// <param name="options">La configuration.</param>
    /// <param name="timeProvider">L'horloge.</param>
    /// <param name="logger">Le journal.</param>
    public TopPlayerWorker(IServiceScopeFactory scopes, IOptions<TopPlayerOptions> options, TimeProvider timeProvider, ILogger<TopPlayerWorker> logger)
    {
        _scopes = scopes;
        _options = options.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.IsEnabled)
        {
            return;
        }

        List<Task> loops = new List<Task>();
        foreach (string region in TopPlayerRules.Regions)
        {
            loops.Add(RepeatAsync(s => s.GetRequiredService<ITopPlayerSurveyService>().SurveyNextAsync(region, stoppingToken), _surveyPause, stoppingToken));
            loops.Add(RepeatAsync(s => s.GetRequiredService<ITopPlayerSearchService>().SearchNextAsync(region, stoppingToken), _searchPause, stoppingToken));
            loops.Add(RepeatAsync(s => s.GetRequiredService<IMasterSweepService>().SweepNextAsync(region, stoppingToken), _searchPause, stoppingToken));
        }

        try
        {
            await Task.WhenAll(loops);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Arrêt normal de l'API.
        }
    }

    // Enchaîne les étapes tant qu'il y a du travail, et fait une pause sinon.
    private async Task RepeatAsync(Func<IServiceProvider, Task<bool>> step, TimeSpan pause, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            bool hasWorked = false;
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                hasWorked = await step(scope.ServiceProvider);
            }
            catch (ExternalServiceUnavailableException ex)
            {
                _logger.LogWarning("Recherche des meilleurs joueurs en attente : {Reason}", ex.Message);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
            {
                // Une erreur imprévue arrêterait la tâche, et l'API avec elle : on la journalise et on réessaie après la pause.
                _logger.LogError(ex, "Échec d'une étape de la recherche des meilleurs joueurs");
            }

            if (!hasWorked)
            {
                await Task.Delay(pause, _timeProvider, ct);
            }
        }
    }
}
