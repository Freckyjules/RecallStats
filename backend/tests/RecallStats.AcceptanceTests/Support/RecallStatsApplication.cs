using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Api.BackgroundTasks;
using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Un lancement de l'API, branché sur une base SQLite donnée, sur le faux Riot et une horloge pilotée.</summary>
public class RecallStatsApplication : WebApplicationFactory<Program>
{
    private readonly string _databasePath;
    private readonly FakeRiot _riot;
    private readonly FakeTopPlayers _topPlayers;
    private readonly FakeTimeProvider _time;

    /// <summary>Prépare un lancement ; deux lancements sur le même fichier partagent leurs données, comme deux ouvertures de l'application.</summary>
    /// <param name="databasePath">Chemin du fichier SQLite.</param>
    /// <param name="riot">Le faux Riot, partagé entre les lancements d'un même scénario.</param>
    /// <param name="topPlayers">Les meilleurs joueurs du scénario.</param>
    /// <param name="time">L'horloge du scénario, partagée entre les lancements.</param>
    public RecallStatsApplication(string databasePath, FakeRiot riot, FakeTopPlayers topPlayers, FakeTimeProvider time)
    {
        _databasePath = databasePath;
        _riot = riot;
        _topPlayers = topPlayers;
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
            services.RemoveAll<IChampionCatalog>();
            services.RemoveAll<IProfileIconCatalog>();
            services.RemoveAll<IItemCatalog>();
            services.RemoveAll<ILoadoutCatalog>();
            services.RemoveAll<IRiotTopPlayerClient>();
            services.RemoveAll<IPatchCatalog>();
            services.RemoveAll<TimeProvider>();

            // Les tâches de fond sont déclenchées par les étapes : sinon, elles se mêleraient au hasard à leurs appels.
            services.Remove(services.Single(s => s.ImplementationType == typeof(RankSurveyWorker)));
            services.Remove(services.Single(s => s.ImplementationType == typeof(TopPlayerWorker)));
            services.AddSingleton<IRiotAccountClient>(_riot);
            services.AddSingleton<IRiotStatsClient>(_riot);
            services.AddSingleton<IRiotTopPlayerClient>(_topPlayers);
            services.AddSingleton<IPatchCatalog, FakePatchCatalog>();
            services.AddSingleton<IChampionCatalog, FakeChampionCatalog>();
            services.AddSingleton<IProfileIconCatalog, FakeProfileIconCatalog>();
            services.AddSingleton<IItemCatalog, FakeItemCatalog>();
            services.AddSingleton<ILoadoutCatalog, FakeLoadoutCatalog>();
            services.AddSingleton<TimeProvider>(_time);
        });
    }
}
