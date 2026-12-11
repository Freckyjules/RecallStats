using RecallStats.Api.ExceptionHandling;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

// L'ordre compte : la panne identifiée d'abord, le filet générique en dernier.
builder.Services.AddExceptionHandler<ExternalServiceUnavailableExceptionHandler>();
builder.Services.AddExceptionHandler<UnhandledExceptionHandler>();

WebApplication app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
