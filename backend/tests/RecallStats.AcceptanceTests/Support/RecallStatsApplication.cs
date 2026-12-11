using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Un lancement de l'API, branché sur une base SQLite donnée et sur le faux Riot.</summary>
public class RecallStatsApplication : WebApplicationFactory<Program>
{
    private readonly string _databasePath;
    private readonly FakeRiotAccountClient _riot;

    /// <summary>Prépare un lancement ; deux lancements sur le même fichier partagent leurs données, comme deux ouvertures de l'application.</summary>
    /// <param name="databasePath">Chemin du fichier SQLite.</param>
    /// <param name="riot">Le faux Riot, partagé entre les lancements d'un même scénario.</param>
    public RecallStatsApplication(string databasePath, FakeRiotAccountClient riot)
    {
        _databasePath = databasePath;
        _riot = riot;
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
            services.AddSingleton<IRiotAccountClient>(_riot);
        });
    }
}
