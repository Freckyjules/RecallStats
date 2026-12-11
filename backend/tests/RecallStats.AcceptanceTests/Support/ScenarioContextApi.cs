using System.Net.Http.Json;
using Reqnroll;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>État d'un scénario : l'application lancée, le faux Riot et la dernière réponse reçue.</summary>
[Binding]
public class ScenarioContextApi : IDisposable
{
    private readonly string _databasePath;
    private readonly FakeRiotAccountClient _riot;
    private RecallStatsApplication _application;
    private HttpClient _client;
    private HttpResponseMessage? _lastResponse;

    /// <summary>Le faux Riot du scénario.</summary>
    public FakeRiotAccountClient Riot
    {
        get { return _riot; }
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

    /// <summary>Lance l'application sur une base vierge, propre au scénario.</summary>
    public ScenarioContextApi()
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"recallstats-{Guid.NewGuid():N}.db");
        _riot = new FakeRiotAccountClient();
        _application = new RecallStatsApplication(_databasePath, _riot);
        _client = _application.CreateClient();
        _lastResponse = null;
    }

    /// <summary>Arrête l'application puis la relance sur la même base, comme un joueur qui ferme et rouvre l'application.</summary>
    public void Restart()
    {
        _client.Dispose();
        _application.Dispose();
        _application = new RecallStatsApplication(_databasePath, _riot);
        _client = _application.CreateClient();
    }

    /// <summary>Lit le corps de la dernière réponse.</summary>
    /// <typeparam name="T">Type attendu du corps.</typeparam>
    /// <returns>Le corps désérialisé.</returns>
    /// <exception cref="InvalidOperationException">Le corps est vide.</exception>
    public async Task<T> ReadLastAsync<T>()
    {
        T? body = await LastResponse.Content.ReadFromJsonAsync<T>();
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
}
