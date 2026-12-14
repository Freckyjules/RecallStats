using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Runes et sorts d'invocateur lus chez Data Dragon et gardés en mémoire.</summary>
public class DataDragonLoadoutCatalog : ILoadoutCatalog
{
    // Une nouvelle version sort toutes les deux semaines environ ; après un échec, on réessaie vite.
    private static readonly TimeSpan _refreshDelay = TimeSpan.FromHours(12);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DataDragonLoadoutCatalog> _logger;
    private readonly SemaphoreSlim _loadLock;
    private IReadOnlyDictionary<int, IconDto> _runes;
    private IReadOnlyDictionary<int, IconDto> _spells;
    private DateTimeOffset _nextLoadAt;

    /// <summary>Initialise des listes vides, chargées à la première demande.</summary>
    /// <param name="httpClientFactory">Les clients HTTP.</param>
    /// <param name="timeProvider">L'horloge.</param>
    /// <param name="logger">Le journal.</param>
    public DataDragonLoadoutCatalog(IHttpClientFactory httpClientFactory, TimeProvider timeProvider, ILogger<DataDragonLoadoutCatalog> logger)
    {
        _httpClientFactory = httpClientFactory;
        _timeProvider = timeProvider;
        _logger = logger;
        _loadLock = new SemaphoreSlim(1, 1);
        _runes = new Dictionary<int, IconDto>();
        _spells = new Dictionary<int, IconDto>();
        _nextLoadAt = DateTimeOffset.MinValue;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<int, IconDto>> GetRunesAsync(CancellationToken ct)
    {
        await EnsureLoadedAsync(ct);
        return _runes;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<int, IconDto>> GetSummonerSpellsAsync(CancellationToken ct)
    {
        await EnsureLoadedAsync(ct);
        return _spells;
    }

    private async Task EnsureLoadedAsync(CancellationToken ct)
    {
        await _loadLock.WaitAsync(ct);
        try
        {
            if (_timeProvider.GetUtcNow() >= _nextLoadAt)
            {
                await LoadAsync(ct);
            }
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
            string version = versions.FirstOrDefault() ?? throw new JsonException("Aucune version annoncée par Data Dragon.");
            List<DataDragonRuneTreeResponse>? trees = await client.GetFromJsonAsync<List<DataDragonRuneTreeResponse>>($"/cdn/{version}/data/fr_FR/runesReforged.json", ct);
            DataDragonSpellsResponse? spells = await client.GetFromJsonAsync<DataDragonSpellsResponse>($"/cdn/{version}/data/fr_FR/summoner.json", ct);

            // Les icônes des runes ne dépendent pas de la version, contrairement à celles des sorts.
            _runes = (trees ?? new List<DataDragonRuneTreeResponse>())
                .SelectMany(t => t.Slots)
                .SelectMany(s => s.Runes)
                .ToDictionary(r => r.Id, r => new IconDto { Name = r.Name, ImageUrl = $"{client.BaseAddress}cdn/img/{r.Icon}" });
            _spells = (spells ?? new DataDragonSpellsResponse()).Data.Values
                .ToDictionary(s => int.Parse(s.Key, CultureInfo.InvariantCulture), s => new IconDto { Name = s.Name, ImageUrl = $"{client.BaseAddress}cdn/{version}/img/spell/{s.Id}.png" });
            _nextLoadAt = _timeProvider.GetUtcNow() + _refreshDelay;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // Sans Data Dragon, la liste des parties reste utilisable, sans ces icônes.
            _logger.LogWarning(ex, "Runes et sorts d'invocateur indisponibles chez Data Dragon");
            _nextLoadAt = _timeProvider.GetUtcNow() + _retryDelay;
        }
    }
}
