using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Dtos;
using Reqnroll;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>État d'un scénario : l'application lancée, le faux Riot, l'horloge et les dernières réponses reçues.</summary>
[Binding]
public class ScenarioContextApi : IDisposable
{
    /// <summary>Options JSON de l'API : noms en camelCase, énumérations en texte.</summary>
    public static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private readonly string _databasePath;
    private readonly FakeRiot _riot;
    private readonly FakeTimeProvider _time;
    private RecallStatsApplication _application;
    private HttpClient _client;
    private HttpResponseMessage? _lastResponse;
    private PlayerStatsDto? _lastStats;
    private string _lastStatsQuery;

    /// <summary>Le faux Riot du scénario.</summary>
    public FakeRiot Riot
    {
        get { return _riot; }
    }

    /// <summary>L'horloge du scénario.</summary>
    public FakeTimeProvider Time
    {
        get { return _time; }
    }

    /// <summary>Client HTTP vers l'application actuellement lancée.</summary>
    public HttpClient Client
    {
        get { return _client; }
    }

    /// <summary>Dernière réponse reçue par une étape « Quand ».</summary>
    /// <exception cref="InvalidOperationException">Aucune action n'a encore été faite.</exception>
    public HttpResponseMessage LastResponse
    {
        get { return _lastResponse ?? throw new InvalidOperationException("Aucune réponse : le scénario n'a encore rien demandé à l'application."); }
        set { _lastResponse = value; }
    }

    /// <summary>Dernières statistiques affichées, <c>null</c> si l'écran des statistiques n'a pas encore été chargé.</summary>
    public PlayerStatsDto? LastStats
    {
        get { return _lastStats; }
    }

    /// <summary>Lance l'application sur une base vierge, propre au scénario.</summary>
    public ScenarioContextApi()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"recallstats-{Guid.NewGuid():N}.db");
        _riot = new FakeRiot();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 11, 20, 0, 0, TimeSpan.Zero));
        _application = new RecallStatsApplication(_databasePath, _riot, _time);
        _client = _application.CreateClient();
        _lastResponse = null;
        _lastStats = null;
        _lastStatsQuery = string.Empty;
    }

    /// <summary>Arrête l'application puis la relance sur la même base, comme un joueur qui ferme et rouvre l'application.</summary>
    public void Restart()
    {
        _client.Dispose();
        _application.Dispose();
        _application = new RecallStatsApplication(_databasePath, _riot, _time);
        _client = _application.CreateClient();
        _lastStats = null;
    }

    /// <summary>Demande les statistiques, comme l'écran au chargement, au changement de période ou à l'actualisation.</summary>
    /// <param name="query">Paramètres de période (ex. <c>period=Last30Days</c>) ; <c>null</c> pour garder la dernière période choisie.</param>
    public async Task LoadStatsAsync(string? query = null)
    {
        _lastStatsQuery = query ?? _lastStatsQuery;
        string url = _lastStatsQuery.Length == 0 ? "/api/player-stats" : $"/api/player-stats?{_lastStatsQuery}";
        _lastResponse = await _client.GetAsync(url);
        if (_lastResponse.IsSuccessStatusCode)
        {
            _lastStats = await _lastResponse.Content.ReadFromJsonAsync<PlayerStatsDto>(JsonOptions);
        }
    }

    /// <summary>Statistiques affichées ; les charge si l'écran vient d'être ouvert.</summary>
    /// <returns>Les dernières statistiques reçues.</returns>
    /// <exception cref="InvalidOperationException">L'API n'a renvoyé aucune statistique.</exception>
    public async Task<PlayerStatsDto> CurrentStatsAsync()
    {
        if (_lastStats is null)
        {
            await LoadStatsAsync();
        }

        return _lastStats ?? throw new InvalidOperationException($"Aucune statistique : l'API a répondu {(int)LastResponse.StatusCode}.");
    }

    /// <summary>Lit le corps de la dernière réponse.</summary>
    /// <typeparam name="T">Type attendu du corps.</typeparam>
    /// <returns>Le corps désérialisé.</returns>
    /// <exception cref="InvalidOperationException">Le corps est vide.</exception>
    public async Task<T> ReadLastAsync<T>()
    {
        T? body = await LastResponse.Content.ReadFromJsonAsync<T>(JsonOptions);
        return body ?? throw new InvalidOperationException("La réponse n'a pas de corps.");
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _client.Dispose();
        _application.Dispose();
        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }

        GC.SuppressFinalize(this);
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
