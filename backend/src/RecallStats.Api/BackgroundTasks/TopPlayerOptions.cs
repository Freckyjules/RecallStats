namespace RecallStats.Api.BackgroundTasks;

/// <summary>Configuration de la recherche des parties des meilleurs joueurs (section <c>TopPlayers</c>).</summary>
public class TopPlayerOptions
{
    private bool _isEnabled;

    /// <summary>Active le recensement et la recherche ; coupés en développement, où la clé Riot est partagée avec l'API en ligne.</summary>
    public bool IsEnabled
    {
        get { return _isEnabled; }
        set { _isEnabled = value; }
    }

    /// <summary>Initialise une recherche active.</summary>
    public TopPlayerOptions()
    {
        _isEnabled = true;
    }
}
