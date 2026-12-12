using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.BackgroundTasks;

/// <summary>Faux relevé qui échoue toujours, et compte ses appels.</summary>
public class FakeRankSurveyService : IRankSurveyService
{
    private readonly SemaphoreSlim _called;
    private int _callCount;

    /// <summary>Nombre de relevés demandés.</summary>
    public int CallCount
    {
        get { return _callCount; }
    }

    /// <summary>Initialise un relevé jamais demandé.</summary>
    public FakeRankSurveyService()
    {
        _called = new SemaphoreSlim(0);
        _callCount = 0;
    }

    /// <inheritdoc />
    public Task<int> SurveyAllAsync(CancellationToken ct)
    {
        _callCount++;
        _called.Release();
        throw new InvalidOperationException("Panne simulée.");
    }

    /// <summary>Attend le prochain relevé, dix secondes au plus.</summary>
    /// <exception cref="TimeoutException">Aucun relevé n'a été demandé à temps.</exception>
    public async Task WaitForCallAsync()
    {
        if (!await _called.WaitAsync(TimeSpan.FromSeconds(10)))
        {
            throw new TimeoutException("Aucun relevé n'a été demandé.");
        }
    }
}
