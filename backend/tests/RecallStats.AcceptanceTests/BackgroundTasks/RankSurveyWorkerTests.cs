using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using RecallStats.Api.BackgroundTasks;
using RecallStats.Application.Interfaces;
using Xunit;

namespace RecallStats.AcceptanceTests.BackgroundTasks;

/// <summary>Tests de la tâche de fond <see cref="RankSurveyWorker"/>, que les scénarios remplacent par un déclenchement à la main.</summary>
public class RankSurveyWorkerTests
{
    /// <summary>La tâche relève au démarrage puis à chaque intervalle, même si un relevé échoue.</summary>
    [Fact]
    public async Task ExecuteAsync_ShouldKeepSurveying_WhenASurveyFails()
    {
        FakeRankSurveyService survey = new FakeRankSurveyService();
        FakeTimeProvider time = new FakeTimeProvider();
        await using ServiceProvider services = new ServiceCollection().AddScoped<IRankSurveyService>(_ => survey).BuildServiceProvider();
        using RankSurveyWorker worker = new RankSurveyWorker(
            services.GetRequiredService<IServiceScopeFactory>(), Options.Create(new RankSurveyOptions()), time, NullLogger<RankSurveyWorker>.Instance);

        await worker.StartAsync(CancellationToken.None);
        await survey.WaitForCallAsync();
        time.Advance(TimeSpan.FromMinutes(5));
        await survey.WaitForCallAsync();
        await worker.StopAsync(CancellationToken.None);

        Assert.Equal(2, survey.CallCount);
    }
}
