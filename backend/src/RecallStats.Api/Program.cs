using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RecallStats.Api.ExceptionHandling;
using RecallStats.Application.Interfaces;
using RecallStats.Application.Services;
using RecallStats.Domain.Repositories;
using RecallStats.Infrastructure.Data;
using RecallStats.Infrastructure.Repositories;
using RecallStats.Infrastructure.Riot;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

// L'ordre compte : la panne identifiée d'abord, le filet générique en dernier.
builder.Services.AddExceptionHandler<ExternalServiceUnavailableExceptionHandler>();
builder.Services.AddExceptionHandler<UnhandledExceptionHandler>();

builder.Services.AddOptions<RiotOptions>()
    .Bind(builder.Configuration.GetSection(RiotOptions.SectionName))
    .ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<RiotOptions>, RiotOptionsValidator>();

builder.Services.AddDbContext<RecallStatsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RecallStats")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ITrackedAccountRepository, EfTrackedAccountRepository>();
builder.Services.AddScoped<ITrackedAccountService, TrackedAccountService>();
builder.Services.AddHttpClient<IRiotAccountClient, RiotAccountClient>((services, client) =>
{
    RiotOptions riot = services.GetRequiredService<IOptions<RiotOptions>>().Value;
    client.DefaultRequestHeaders.Add("X-Riot-Token", riot.ApiKey);
    client.Timeout = TimeSpan.FromSeconds(riot.TimeoutSeconds);
});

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

/// <summary>Point d'entrée, rendu public pour les tests d'intégration (<c>WebApplicationFactory</c>).</summary>
public partial class Program
{
}
