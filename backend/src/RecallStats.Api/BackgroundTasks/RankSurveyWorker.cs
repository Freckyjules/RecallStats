using Microsoft.Extensions.Options;
using RecallStats.Application.Interfaces;

namespace RecallStats.Api.BackgroundTasks;

/// <summary>Tâche de fond qui relève régulièrement le rang des joueurs suivis, tant que l'API est en marche.</summary>
public class RankSurveyWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly RankSurveyOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<RankSurveyWorker> _logger;

    /// <summary>Initialise la tâche avec de quoi créer les services à chaque vérification, son rythme et l'horloge.</summary>
    /// <param name="scopes">La création des services, propres à chaque vérification.</param>
    /// <param name="options">Le rythme des vérifications.</param>
    /// <param name="timeProvider">L'horloge.</param>
    /// <param name="logger">Le journal.</param>
    public RankSurveyWorker(IServiceScopeFactory scopes, IOptions<RankSurveyOptions> options, TimeProvider timeProvider, ILogger<RankSurveyWorker> logger)
    {
        _scopes = scopes;
        _options = options.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // La minuterie n'empile pas les vérifications : si l'une dure trop longtemps, la suivante attend qu'elle finisse.
        using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMinutes(_options.IntervalMinutes), _timeProvider);
        try
        {
            do
            {
                await SurveyAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Arrêt normal de l'API.
        }
    }

    private async Task SurveyAsync(CancellationToken ct)
    {
        try
        {
            await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
            int surveyed = await scope.ServiceProvider.GetRequiredService<IRankSurveyService>().SurveyAllAsync(ct);
            _logger.LogDebug("Rang relevé pour {PlayerCount} joueur(s)", surveyed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            // Une erreur imprévue arrêterait la tâche, et l'API avec elle : on la journalise et on réessaie au tour suivant.
            _logger.LogError(ex, "Échec du relevé automatique du rang");
        }
    }
}
