using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using RecallStats.Api.BackgroundTasks;
using RecallStats.Api.ExceptionHandling;
using RecallStats.Api.RequestedPlayers;
using RecallStats.Application.Interfaces;
using RecallStats.Application.LiveGame;
using RecallStats.Application.PlayerStats;
using RecallStats.Application.Services;
using RecallStats.Application.TopPlayers;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.DataDragon;
using RecallStats.Infrastructure.Repositories;
using RecallStats.Infrastructure.Riot;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

// L'ordre compte : la panne identifiée d'abord, le filet générique en dernier.
builder.Services.AddExceptionHandler<ExternalServiceUnavailableExceptionHandler>();
builder.Services.AddExceptionHandler<UnhandledExceptionHandler>();

builder.Services.AddOptions<RiotOptions>()
    .Bind(builder.Configuration.GetSection(RiotOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<RiotOptions>, RiotOptionsValidator>();

builder.Services.AddOptions<SeasonOptions>()
    .Bind(builder.Configuration.GetSection("Season"))
    .ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<SeasonOptions>, SeasonOptionsValidator>();

builder.Services.AddOptions<RankSurveyOptions>()
    .Bind(builder.Configuration.GetSection(RankSurveyOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<RankSurveyOptions>, RankSurveyOptionsValidator>();

builder.Services.AddOptions<TopPlayerOptions>().Bind(builder.Configuration.GetSection("TopPlayers"));

builder.Services.AddDbContext<RecallStatsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RecallStats")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<PlayerStatsRefreshLock>();
builder.Services.AddSingleton<SeasonMatchIndex>();
builder.Services.AddSingleton<LiveGameTracker>();
builder.Services.AddSingleton<TopPlayerSearches>();
builder.Services.AddSingleton<MasterSweeps>();
builder.Services.AddSingleton<RiotCallBudget>();
builder.Services.AddSingleton<IRiotCallBudget>(services => services.GetRequiredService<RiotCallBudget>());
builder.Services.AddSingleton<IPatchCatalog, DataDragonPatchCatalog>();
builder.Services.AddSingleton<DataDragonChampionCatalog>();
builder.Services.AddSingleton<IChampionCatalog>(sp => sp.GetRequiredService<DataDragonChampionCatalog>());
builder.Services.AddSingleton<IProfileIconCatalog>(sp => sp.GetRequiredService<DataDragonChampionCatalog>());
builder.Services.AddSingleton<IItemCatalog, DataDragonItemCatalog>();
builder.Services.AddSingleton<ILoadoutCatalog, DataDragonLoadoutCatalog>();
builder.Services.AddScoped<ITrackedAccountRepository, EfTrackedAccountRepository>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IRequestedPlayer, HeaderRequestedPlayer>();
builder.Services.AddScoped<IRankedQueueStatsRepository, EfRankedQueueStatsRepository>();
builder.Services.AddScoped<IPlayedMatchRepository, EfPlayedMatchRepository>();
builder.Services.AddScoped<IRankSnapshotRepository, EfRankSnapshotRepository>();
builder.Services.AddScoped<IMatchupNoteRepository, EfMatchupNoteRepository>();
builder.Services.AddScoped<IGameDebriefRepository, EfGameDebriefRepository>();
builder.Services.AddScoped<ITopPlayerRepository, EfTopPlayerRepository>();
builder.Services.AddScoped<ITopPlayerMatchRepository, EfTopPlayerMatchRepository>();
builder.Services.AddScoped<ITopPlayerSearchRepository, EfTopPlayerSearchRepository>();
builder.Services.AddScoped<ITrackedAccountService, TrackedAccountService>();
builder.Services.AddScoped<IAccountProfileService, AccountProfileService>();
builder.Services.AddScoped<IPlayerStatsService, PlayerStatsService>();
builder.Services.AddScoped<IRankHistoryService, RankHistoryService>();
builder.Services.AddScoped<IRankImportService, RankImportService>();
builder.Services.AddScoped<IRankSurveyService, RankSurveyService>();
builder.Services.AddScoped<IMatchSyncService, MatchSyncService>();
builder.Services.AddScoped<IRoleStatsService, RoleStatsService>();
builder.Services.AddScoped<IChampionStatsService, ChampionStatsService>();
builder.Services.AddScoped<IMatchupService, MatchupService>();
builder.Services.AddScoped<IMatchupPreparationService, MatchupPreparationService>();
builder.Services.AddScoped<ILiveGameService, LiveGameService>();
builder.Services.AddScoped<IMatchupNoteService, MatchupNoteService>();
builder.Services.AddScoped<IDebriefService, DebriefService>();
builder.Services.AddScoped<ITopPlayerSurveyService, TopPlayerSurveyService>();
builder.Services.AddScoped<ITopPlayerSearchService, TopPlayerSearchService>();
builder.Services.AddScoped<ITopPlayerItemsService, TopPlayerItemsService>();
builder.Services.AddScoped<IMasterSweepService, MasterSweepService>();
builder.Services.AddScoped<IGameListService, GameListService>();
AddRiotClient(builder.Services.AddHttpClient<IRiotAccountClient, RiotAccountClient>(), true);
AddRiotClient(builder.Services.AddHttpClient<IRiotStatsClient, RiotStatsClient>(), true);
AddRiotClient(builder.Services.AddHttpClient<IRiotTopPlayerClient, RiotTopPlayerClient>(), false);

builder.Services.AddHttpClient(DataDragonChampionCatalog.HttpClientName, client =>
{
    client.BaseAddress = new Uri("https://ddragon.leagueoflegends.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHostedService<RankSurveyWorker>();
builder.Services.AddHostedService<TopPlayerWorker>();

WebApplication app = builder.Build();

// La base est locale à la machine du joueur : on l'amène au dernier schéma à chaque démarrage.
using (IServiceScope scope = app.Services.CreateScope())
{
    RecallStatsDbContext context = scope.ServiceProvider.GetRequiredService<RecallStatsDbContext>();
    await context.Database.MigrateAsync();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();

// Clé et délais communs aux clients Riot. Les nouvelles tentatives respectent l'en-tête Retry-After :
// une clé de développement est limitée à 100 appels toutes les 2 minutes, et une première synchronisation des parties peut l'atteindre.
static void AddRiotClient(IHttpClientBuilder client, bool isPriority)
{
    client.ConfigureHttpClient((services, http) =>
    {
        RiotOptions riot = services.GetRequiredService<IOptions<RiotOptions>>().Value;
        http.DefaultRequestHeaders.Add("X-Riot-Token", riot.ApiKey);

        // Le délai total est porté par la stratégie de résilience, qui inclut les attentes entre deux tentatives.
        http.Timeout = Timeout.InfiniteTimeSpan;
    });
    client.AddStandardResilienceHandler().Configure((HttpStandardResilienceOptions options, IServiceProvider services) =>
    {
        RiotOptions riot = services.GetRequiredService<IOptions<RiotOptions>>().Value;
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(riot.TimeoutSeconds);
        options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(riot.TimeoutSeconds * 3);
        options.Retry.MaxRetryAttempts = 4;
        options.Retry.MaxDelay = TimeSpan.FromMinutes(2);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(5);
    });

    // Après la stratégie de résilience, pour compter aussi les nouvelles tentatives.
    client.AddHttpMessageHandler(services => new RiotCallRecorder(services.GetRequiredService<RiotCallBudget>(), isPriority));
}

/// <summary>Point d'entrée, rendu public pour les tests d'intégration (<c>WebApplicationFactory</c>).</summary>
public partial class Program
{
}
