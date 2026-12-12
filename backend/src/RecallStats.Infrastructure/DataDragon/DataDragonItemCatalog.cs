using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Interfaces;
using RecallStats.Application.Items;

namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Objets du jeu lus chez Data Dragon et gardés en mémoire.</summary>
public class DataDragonItemCatalog : IItemCatalog
{
    // Une nouvelle version sort toutes les deux semaines environ ; après un échec, on réessaie vite.
    private static readonly TimeSpan _refreshDelay = TimeSpan.FromHours(12);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DataDragonItemCatalog> _logger;
    private readonly SemaphoreSlim _loadLock;
    private IReadOnlyDictionary<int, CatalogItem> _items;
    private DateTimeOffset _nextLoadAt;

    /// <summary>Initialise une liste vide, chargée à la première demande.</summary>
    /// <param name="httpClientFactory">Les clients HTTP.</param>
    /// <param name="timeProvider">L'horloge.</param>
    /// <param name="logger">Le journal.</param>
    public DataDragonItemCatalog(IHttpClientFactory httpClientFactory, TimeProvider timeProvider, ILogger<DataDragonItemCatalog> logger)
    {
        _httpClientFactory = httpClientFactory;
        _timeProvider = timeProvider;
        _logger = logger;
        _loadLock = new SemaphoreSlim(1, 1);
        _items = new Dictionary<int, CatalogItem>();
        _nextLoadAt = DateTimeOffset.MinValue;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<int, CatalogItem>> GetAllAsync(CancellationToken ct)
    {
        await _loadLock.WaitAsync(ct);
        try
        {
            if (_timeProvider.GetUtcNow() >= _nextLoadAt)
            {
                await LoadAsync(ct);
            }

            return _items;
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
            string latest = versions.FirstOrDefault() ?? throw new JsonException("Aucune version annoncée par Data Dragon.");
            Dictionary<int, CatalogItem> items = await ReadAsync(client, latest, ct);

            // Un objet retiré en cours de saison n'est plus terminé dans la dernière version : celle du début de saison le connaît encore.
            string season = latest[..(latest.IndexOf('.') + 1)];
            string first = versions.Last(v => v.StartsWith(season, StringComparison.Ordinal));
            foreach ((int id, CatalogItem old) in await ReadAsync(client, first, ct))
            {
                bool isKnown = items.TryGetValue(id, out CatalogItem? current) && current.Category != ItemCategory.Other;
                if (!isKnown && old.Category != ItemCategory.Other)
                {
                    items[id] = old;
                }
            }

            _items = items;
            _nextLoadAt = _timeProvider.GetUtcNow() + _refreshDelay;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // Sans Data Dragon, l'application reste utilisable, sans les objets des matchups.
            _logger.LogWarning(ex, "Liste des objets indisponible chez Data Dragon");
            _nextLoadAt = _timeProvider.GetUtcNow() + _retryDelay;
        }
    }

    private static async Task<Dictionary<int, CatalogItem>> ReadAsync(HttpClient client, string version, CancellationToken ct)
    {
        DataDragonItemsResponse file = await client.GetFromJsonAsync<DataDragonItemsResponse>($"/cdn/{version}/data/fr_FR/item.json", ct)
            ?? throw new JsonException("Liste d'objets vide.");
        Dictionary<int, CatalogItem> items = new Dictionary<int, CatalogItem>();
        foreach ((string key, DataDragonItemResponse item) in file.Data)
        {
            int id = int.Parse(key, CultureInfo.InvariantCulture);
            items[id] = new CatalogItem
            {
                Id = id,
                Name = item.Name,
                ImageUrl = $"{client.BaseAddress}cdn/{version}/img/item/{key}.png",
                Category = ItemCategories.Of(item, file.Data)
            };
        }

        return items;
    }
}
