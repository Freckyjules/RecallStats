using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Un lancement de l'API, branché sur une base SQLite donnée, sur le faux Riot, le faux jeu et une horloge pilotée.</summary>
public class RecallStatsApplication : WebApplicationFactory<Program>
{
    private readonly string _databasePath;
    private readonly FakeRiot _riot;
    private readonly FakeLiveClient _live;
    private readonly FakeTimeProvider _time;

    /// <summary>Prépare un lancement ; deux lancements sur le même fichier partagent leurs données, comme deux ouvertures de l'application.</summary>
    /// <param name="databasePath">Chemin du fichier SQLite.</param>
    /// <param name="riot">Le faux Riot, partagé entre les lancements d'un même scénario.</param>
    /// <param name="live">Le faux client de jeu, partagé entre les lancements.</param>
    /// <param name="time">L'horloge du scénario, partagée entre les lancements.</param>
    public RecallStatsApplication(string databasePath, FakeRiot riot, FakeLiveClient live, FakeTimeProvider time)
    {
        _databasePath = databasePath;
        _riot = riot;
        _live = live;
        _time = time;
    }

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:RecallStats", $"Data Source={_databasePath};Pooling=False");
        builder.UseSetting("Riot:ApiKey", "cle-de-test");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IRiotAccountClient>();
            services.RemoveAll<IRiotStatsClient>();
            services.RemoveAll<ILiveClient>();
            services.RemoveAll<IChampionCatalog>();
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<IRiotAccountClient>(_riot);
            services.AddSingleton<IRiotStatsClient>(_riot);
            services.AddSingleton<ILiveClient>(_live);
            services.AddSingleton<IChampionCatalog, FakeChampionCatalog>();
            services.AddSingleton<TimeProvider>(_time);
        });
    }
}
