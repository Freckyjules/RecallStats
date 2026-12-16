using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Enums;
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
    private readonly FakeTopPlayers _topPlayers;
    private readonly FakeTimeProvider _time;
    private readonly FakePcApplication _live;
    private readonly FakeDevice _device;
    private RecallStatsApplication _application;
    private HttpClient _client;
    private HttpResponseMessage? _lastResponse;
    private PlayerStatsDto? _lastStats;
    private string _lastStatsQuery;
    private RankHistoryDto? _lastHistory;
    private string _historyQueue;
    private string _historyView;
    private RankPointDto? _hoveredPoint;
    private RoleStatsDto? _lastRoleStats;
    private string _roleQueue;
    private ChampionStatsDto? _lastChampionStats;
    private string _championQueue;
    private LiveGameDto? _lastLive;
    private string _lastLiveJson;
    private MatchupDto? _matchupPage;
    private bool _showsTopPlayers;
    private bool _showsMasterPlayers;
    private TopPlayerItemsDto? _topItems;

    /// <summary>Le faux Riot du scénario.</summary>
    public FakeRiot Riot
    {
        get { return _riot; }
    }

    /// <summary>Les meilleurs joueurs du scénario.</summary>
    public FakeTopPlayers TopPlayers
    {
        get { return _topPlayers; }
    }

    /// <summary>Choix retenu par l'appareil : <c>true</c> pour « Spécialistes » ou « Master + », <c>false</c> pour « Mes objets ».</summary>
    public bool ShowsTopPlayers
    {
        get { return _showsTopPlayers; }
        set { _showsTopPlayers = value; }
    }

    /// <summary>Indique que le choix retenu est « Master + » plutôt que « Spécialistes ».</summary>
    public bool ShowsMasterPlayers
    {
        get { return _showsMasterPlayers; }
        set { _showsMasterPlayers = value; }
    }

    /// <summary>Objets des meilleurs joueurs affichés ; <c>null</c> si l'écran montre ceux du joueur.</summary>
    public TopPlayerItemsDto? TopItems
    {
        get { return _topItems; }
    }

    /// <summary>L'horloge du scénario.</summary>
    public FakeTimeProvider Time
    {
        get { return _time; }
    }

    /// <summary>La fausse application PC du scénario.</summary>
    public FakePcApplication Live
    {
        get { return _live; }
    }

    /// <summary>Dernière situation de la partie en cours affichée.</summary>
    /// <exception cref="InvalidOperationException">L'application n'a pas encore regardé le jeu.</exception>
    public LiveGameDto LastLive
    {
        get { return _lastLive ?? throw new InvalidOperationException("La partie en cours n'a pas été demandée."); }
    }

    /// <summary>Matchup de la page ouverte hors partie ; <c>null</c> si aucune n'est ouverte.</summary>
    public MatchupDto? MatchupPage
    {
        get { return _matchupPage; }
        set { _matchupPage = value; }
    }

    /// <summary>Indique que l'application a déjà regardé le jeu.</summary>
    public bool HasLive => _lastLive is not null;

    /// <summary>Réponse brute de la partie en cours, pour vérifier ce qui n'y figure pas.</summary>
    public string LastLiveJson
    {
        get { return _lastLiveJson; }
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

    /// <summary>Indique qu'une étape « Quand » a déjà reçu une réponse.</summary>
    public bool HasLastResponse => _lastResponse is not null;

    /// <summary>Dernière courbe d'évolution affichée, <c>null</c> si elle n'a pas encore été chargée.</summary>
    public RankHistoryDto? LastHistory
    {
        get { return _lastHistory; }
    }

    /// <summary>Point survolé sur la courbe.</summary>
    /// <exception cref="InvalidOperationException">Aucun point n'a été survolé.</exception>
    public RankPointDto HoveredPoint
    {
        get { return _hoveredPoint ?? throw new InvalidOperationException("Aucun point n'a été survolé."); }
        set { _hoveredPoint = value; }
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
        _topPlayers = new FakeTopPlayers();
        // Départ fin novembre : les historiques des scénarios (décembre 2026) se rejouent en avançant l'horloge.
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 11, 25, 0, 0, 0, TimeSpan.Zero));
        _live = new FakePcApplication();
        _device = new FakeDevice();
        _application = new RecallStatsApplication(_databasePath, _riot, _topPlayers, _time);
        _client = _device.Connect(_application);
        _lastResponse = null;
        _lastStats = null;
        _lastStatsQuery = string.Empty;
        _lastHistory = null;
        _historyQueue = "SoloDuo";
        _historyView = "PerGame";
        _hoveredPoint = null;
        _lastRoleStats = null;
        _roleQueue = "SoloDuo";
        _lastChampionStats = null;
        _championQueue = "SoloDuo";
        _lastLive = null;
        _lastLiveJson = string.Empty;
        _matchupPage = null;
        _showsTopPlayers = false;
        _showsMasterPlayers = false;
        _topItems = null;
    }

    /// <summary>Ouvre RecallStats sur un autre appareil, qui n'a pas encore de compte.</summary>
    /// <returns>Le client HTTP de cet appareil.</returns>
    public HttpClient OpenOtherDevice() => new FakeDevice().Connect(_application);

    /// <summary>Arrête l'application puis la relance sur la même base, comme un joueur qui ferme et rouvre l'application.</summary>
    public void Restart()
    {
        _client.Dispose();
        _application.Dispose();
        _application = new RecallStatsApplication(_databasePath, _riot, _topPlayers, _time);
        _client = _device.Connect(_application);
        _lastStats = null;
        _lastHistory = null;
    }

    /// <summary>Relève le rang des joueurs suivis, comme la tâche de fond de l'API toutes les 5 minutes.</summary>
    public async Task SurveyRanksAsync()
    {
        _time.Advance(TimeSpan.FromMinutes(5));
        await using AsyncServiceScope scope = _application.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IRankSurveyService>().SurveyAllAsync(CancellationToken.None);
    }

    /// <summary>Charge les objets des meilleurs joueurs d'un matchup, si l'appareil a retenu ce choix.</summary>
    /// <param name="championId">Le champion joué.</param>
    /// <param name="opponentId">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    public async Task LoadTopItemsAsync(string championId, string opponentId, LaneRole role)
    {
        _topItems = null;
        if (!_showsTopPlayers)
        {
            return;
        }

        MatchupQueryDto query = new MatchupQueryDto { ChampionId = championId, OpponentId = opponentId, Role = role };
        string source = _showsMasterPlayers ? "Master" : "Specialists";
        HttpResponseMessage response = await _client.PostAsJsonAsync($"/api/top-player-items/search?source={source}", query, JsonOptions);
        response.EnsureSuccessStatusCode();
        _topItems = await response.Content.ReadFromJsonAsync<TopPlayerItemsDto>(JsonOptions);
    }

    /// <summary>Recense tous les meilleurs joueurs, comme la tâche de fond de l'API.</summary>
    public async Task SurveyTopPlayersAsync()
    {
        foreach (string region in TopPlayerRules.Regions)
        {
            bool hasWorked = true;
            while (hasWorked)
            {
                await using AsyncServiceScope scope = _application.Services.CreateAsyncScope();
                hasWorked = await scope.ServiceProvider.GetRequiredService<ITopPlayerSurveyService>().SurveyNextAsync(region, CancellationToken.None);
            }
        }
    }

    /// <summary>Avance d'une lecture la recherche des parties sur un serveur, comme la tâche de fond de l'API.</summary>
    /// <param name="region">Le serveur.</param>
    /// <returns><c>false</c> quand il n'y a plus rien à lire.</returns>
    public async Task<bool> SearchTopMatchesOnceAsync(string region)
    {
        await using AsyncServiceScope scope = _application.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ITopPlayerSearchService>().SearchNextAsync(region, CancellationToken.None);
    }

    /// <summary>Avance d'un appel la lecture des parties Master et plus sur un serveur, comme la tâche de fond de l'API.</summary>
    /// <param name="region">Le serveur.</param>
    /// <returns><c>false</c> quand il n'y a plus rien à lire.</returns>
    public async Task<bool> SweepMasterMatchesOnceAsync(string region)
    {
        await using AsyncServiceScope scope = _application.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IMasterSweepService>().SweepNextAsync(region, CancellationToken.None);
    }

    /// <summary>Avance l'horloge jusqu'à un moment donné ; ne recule jamais.</summary>
    /// <param name="moment">Le moment voulu.</param>
    public void AdvanceTo(DateTimeOffset moment)
    {
        if (moment > _time.GetUtcNow())
        {
            _time.SetUtcNow(moment);
        }
    }

    /// <summary>Demande la courbe d'évolution, comme l'écran ; garde la file, l'affichage et la période choisis.</summary>
    /// <param name="queue">File à tracer, <c>null</c> pour garder la précédente.</param>
    /// <param name="view">Affichage, <c>null</c> pour garder le précédent.</param>
    public async Task LoadHistoryAsync(string? queue = null, string? view = null)
    {
        _historyQueue = queue ?? _historyQueue;
        _historyView = view ?? _historyView;
        string period = _lastStatsQuery.Length == 0 ? string.Empty : $"&{_lastStatsQuery}";
        HttpResponseMessage response = await _client.GetAsync($"/api/rank-history?queue={_historyQueue}&view={_historyView}{period}");
        response.EnsureSuccessStatusCode();
        _lastHistory = await response.Content.ReadFromJsonAsync<RankHistoryDto>(JsonOptions);
    }

    /// <summary>Regarde le jeu, comme l'application le fait toutes les quelques secondes : une partie lue est envoyée, sinon la situation est demandée.</summary>
    public async Task LoadLiveAsync()
    {
        LiveClientGameDto? game = _live.ReadGame();
        HttpResponseMessage response = game is null
            ? await _client.GetAsync("/api/live-game")
            : await _client.PostAsJsonAsync("/api/live-game/observation", game, JsonOptions);
        response.EnsureSuccessStatusCode();
        _lastLiveJson = await response.Content.ReadAsStringAsync();
        _lastLive = JsonSerializer.Deserialize<LiveGameDto>(_lastLiveJson, JsonOptions);
    }

    /// <summary>Dernières stats par rôle affichées.</summary>
    /// <exception cref="InvalidOperationException">Les stats par rôle n'ont pas été ouvertes.</exception>
    public RoleStatsDto LastRoleStats
    {
        get { return _lastRoleStats ?? throw new InvalidOperationException("Les stats par rôle n'ont pas été chargées."); }
    }

    /// <summary>Dernières stats par champion affichées.</summary>
    /// <exception cref="InvalidOperationException">Les stats par champion n'ont pas été ouvertes.</exception>
    public ChampionStatsDto LastChampionStats
    {
        get { return _lastChampionStats ?? throw new InvalidOperationException("Les stats par champion n'ont pas été chargées."); }
    }

    /// <summary>Demande les stats par champion, parties synchronisées ; garde le type de partie et la période choisis.</summary>
    /// <param name="queue">Type de partie, vide pour tous, <c>null</c> pour garder le précédent (Solo/Duo à l'ouverture, comme l'écran).</param>
    public async Task LoadChampionStatsAsync(string? queue = null)
    {
        _championQueue = queue ?? _championQueue;
        await SyncMatchesAsync();
        string period = _lastStatsQuery.Length == 0 ? string.Empty : $"&{_lastStatsQuery}";
        _lastChampionStats = await _client.GetFromJsonAsync<ChampionStatsDto>($"/api/champion-stats?queue={_championQueue}{period}", JsonOptions);
    }

    /// <summary>Synchronise toutes les parties de la saison, comme l'application le fait en tâche de fond.</summary>
    public async Task SyncMatchesAsync()
    {
        MatchSyncDto? progress;
        do
        {
            HttpResponseMessage response = await _client.PostAsync("/api/match-sync", null);
            response.EnsureSuccessStatusCode();
            progress = await response.Content.ReadFromJsonAsync<MatchSyncDto>(JsonOptions);
        }
        while (progress is { Pending: > 0 } or { ItemsPending: > 0 });
    }

    /// <summary>Demande les stats par rôle, parties synchronisées ; garde le type de partie et la période choisis.</summary>
    /// <param name="queue">Type de partie, vide pour tous, <c>null</c> pour garder le précédent (Solo/Duo à l'ouverture, comme l'écran).</param>
    public async Task LoadRoleStatsAsync(string? queue = null)
    {
        _roleQueue = queue ?? _roleQueue;
        await SyncMatchesAsync();
        string period = _lastStatsQuery.Length == 0 ? string.Empty : $"&{_lastStatsQuery}";
        _lastRoleStats = await _client.GetFromJsonAsync<RoleStatsDto>($"/api/role-stats?queue={_roleQueue}{period}", JsonOptions);
    }

    /// <summary>Courbe affichée ; la charge si l'écran vient d'être ouvert.</summary>
    /// <returns>La dernière courbe reçue.</returns>
    /// <exception cref="InvalidOperationException">L'API n'a renvoyé aucune courbe.</exception>
    public async Task<RankHistoryDto> CurrentHistoryAsync()
    {
        if (_lastHistory is null)
        {
            await LoadHistoryAsync();
        }

        return _lastHistory ?? throw new InvalidOperationException("Aucune courbe d'évolution.");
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
