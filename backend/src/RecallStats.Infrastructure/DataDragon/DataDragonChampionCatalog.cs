using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Infrastructure.DataDragon;

/// <summary>Champions lus dans Data Dragon, les données publiques de Riot, et gardés en mémoire ; donne aussi les icônes de profil de la même version.</summary>
public class DataDragonChampionCatalog : IChampionCatalog, IProfileIconCatalog
{
    /// <summary>Nom du client HTTP configuré pour Data Dragon.</summary>
    public const string HttpClientName = "DataDragon";

    // Une nouvelle version sort toutes les deux semaines environ ; après un échec, on réessaie vite.
    private static readonly TimeSpan _refreshDelay = TimeSpan.FromHours(12);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DataDragonChampionCatalog> _logger;
    private readonly SemaphoreSlim _loadLock;
    private IReadOnlyList<ChampionDto> _champions;
    private string _version;
    private DateTimeOffset _nextLoadAt;

    /// <summary>Initialise un catalogue vide, chargé à la première demande.</summary>
    /// <param name="httpClientFactory">La fabrique de clients HTTP.</param>
    /// <param name="timeProvider">L'horloge, pour rafraîchir la liste.</param>
    /// <param name="logger">Le journal des chargements.</param>
    public DataDragonChampionCatalog(IHttpClientFactory httpClientFactory, TimeProvider timeProvider, ILogger<DataDragonChampionCatalog> logger)
    {
        _httpClientFactory = httpClientFactory;
        _timeProvider = timeProvider;
        _logger = logger;
        _loadLock = new SemaphoreSlim(1, 1);
        _champions = new List<ChampionDto>();
        _version = string.Empty;
        _nextLoadAt = DateTimeOffset.MinValue;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ChampionDto>> GetAllAsync(CancellationToken ct)
    {
        await _loadLock.WaitAsync(ct);
        try
        {
            if (_timeProvider.GetUtcNow() >= _nextLoadAt)
            {
                await LoadAsync(ct);
            }

            return _champions;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    /// <inheritdoc />
    public async Task<ChampionDto> GetAsync(string championId, CancellationToken ct)
    {
        IReadOnlyList<ChampionDto> champions = await GetAllAsync(ct);
        return champions.FirstOrDefault(c => string.Equals(c.Id, championId, StringComparison.OrdinalIgnoreCase))
            ?? new ChampionDto { Id = championId, Name = championId };
    }

    /// <inheritdoc />
    public async Task<string> GetUrlAsync(int profileIconId, CancellationToken ct)
    {
        // Le chargement des champions lit aussi la version du jeu, nécessaire à l'adresse de l'icône.
        await GetAllAsync(ct);
        if (_version.Length == 0)
        {
            return string.Empty;
        }

        Uri? baseAddress = _httpClientFactory.CreateClient(HttpClientName).BaseAddress;
        return $"{baseAddress}cdn/{_version}/img/profileicon/{profileIconId}.png";
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        try
        {
            HttpClient client = _httpClientFactory.CreateClient(HttpClientName);
            List<string>? versions = await client.GetFromJsonAsync<List<string>>("/api/versions.json", ct);
            string version = versions?.FirstOrDefault() ?? throw new JsonException("Aucune version annoncée par Data Dragon.");
            DataDragonChampionsResponse? file = await client.GetFromJsonAsync<DataDragonChampionsResponse>($"/cdn/{version}/data/fr_FR/champion.json", ct);
            StringComparer french = StringComparer.Create(CultureInfo.GetCultureInfo("fr-FR"), true);
            _champions = (file?.Data.Values ?? Enumerable.Empty<DataDragonChampionResponse>())
                .Select(c => new ChampionDto
                {
                    Id = c.Id,
                    Key = int.TryParse(c.Key, CultureInfo.InvariantCulture, out int key) ? key : 0,
                    Name = c.Name,
                    ImageUrl = $"{client.BaseAddress}cdn/{version}/img/champion/{c.Id}.png",
                    SplashUrl = $"{client.BaseAddress}cdn/img/champion/splash/{c.Id}_0.jpg"
                })
                .OrderBy(c => c.Name, french)
                .ToList();
            _version = version;
            _nextLoadAt = _timeProvider.GetUtcNow() + _refreshDelay;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !ct.IsCancellationRequested))
        {
            // Sans Data Dragon, l'application reste utilisable avec les identifiants bruts et sans portraits.
            _logger.LogWarning(ex, "Liste des champions indisponible chez Data Dragon");
            _nextLoadAt = _timeProvider.GetUtcNow() + _retryDelay;
        }
    }
}
