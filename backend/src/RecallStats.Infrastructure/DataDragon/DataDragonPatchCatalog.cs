using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Patchs du jeu lus chez Data Dragon et gardés en mémoire.</summary>
public class DataDragonPatchCatalog : IPatchCatalog
{
    // Un patch sort toutes les deux semaines environ ; après un échec, on réessaie vite.
    private static readonly TimeSpan _refreshDelay = TimeSpan.FromHours(1);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DataDragonPatchCatalog> _logger;
    private readonly SemaphoreSlim _loadLock;
    private IReadOnlyList<string> _patches;
    private DateTimeOffset _nextLoadAt;

    /// <summary>Initialise une liste vide, chargée à la première demande.</summary>
    /// <param name="httpClientFactory">Les clients HTTP.</param>
    /// <param name="timeProvider">L'horloge.</param>
    /// <param name="logger">Le journal.</param>
    public DataDragonPatchCatalog(IHttpClientFactory httpClientFactory, TimeProvider timeProvider, ILogger<DataDragonPatchCatalog> logger)
    {
        _httpClientFactory = httpClientFactory;
        _timeProvider = timeProvider;
        _logger = logger;
        _loadLock = new SemaphoreSlim(1, 1);
        _patches = new List<string>();
        _nextLoadAt = DateTimeOffset.MinValue;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetRecentAsync(int count, CancellationToken ct)
    {
        await _loadLock.WaitAsync(ct);
        try
        {
            if (_timeProvider.GetUtcNow() >= _nextLoadAt)
            {
                await LoadAsync(ct);
            }

            return _patches.Take(count).ToList();
        }
        finally
        {
            _loadLock.Release();
        }
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        try
        {
            HttpClient client = _httpClientFactory.CreateClient(DataDragonChampionCatalog.HttpClientName);
            List<string> versions = await client.GetFromJsonAsync<List<string>>("/api/versions.json", ct) ?? new List<string>();

            // « 16.24.1 » et « 16.24.2 » sont le même patch pour le jeu : seuls les deux premiers nombres comptent.
            _patches = versions.Select(v => string.Join('.', v.Split('.').Take(2))).Distinct().ToList();
            _nextLoadAt = _timeProvider.GetUtcNow() + _refreshDelay;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            _logger.LogWarning(ex, "Liste des patchs indisponible chez Data Dragon");
            _nextLoadAt = _timeProvider.GetUtcNow() + _retryDelay;
        }
    }
}
