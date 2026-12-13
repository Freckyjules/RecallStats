namespace RecallStats.Infrastructure.Riot;

/// <summary>Signale chaque appel envoyé à Riot, nouvelles tentatives comprises, au compteur partagé.</summary>
public class RiotCallRecorder : DelegatingHandler
{
    private readonly RiotCallBudget _budget;
    private readonly bool _isPriority;

    /// <summary>Initialise le relais d'un client.</summary>
    /// <param name="budget">Le compteur partagé.</param>
    /// <param name="isPriority"><c>true</c> si le client sert les joueurs suivis.</param>
    public RiotCallRecorder(RiotCallBudget budget, bool isPriority)
    {
        _budget = budget;
        _isPriority = isPriority;
    }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.RequestUri is not null)
        {
            _budget.Record(request.RequestUri.Host, _isPriority);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
