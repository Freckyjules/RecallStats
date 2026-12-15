namespace RecallStats.Application.TopPlayers;

/// <summary>Lectures en cours des parties des joueurs Master et plus, une par serveur, gardées en mémoire.</summary>
/// <remarks>Après un redémarrage, le joueur en cours est relu ; les parties déjà lues ne sont pas redemandées à Riot.</remarks>
public class MasterSweeps
{
    private readonly object _lock;
    private readonly Dictionary<string, MasterSweep> _sweeps;

    /// <summary>Initialise des lectures vides.</summary>
    public MasterSweeps()
    {
        _lock = new object();
        _sweeps = new Dictionary<string, MasterSweep>();
    }

    /// <summary>Lecture d'un serveur.</summary>
    /// <param name="region">Code du serveur.</param>
    /// <returns>La lecture, créée au besoin.</returns>
    public MasterSweep For(string region)
    {
        lock (_lock)
        {
            if (!_sweeps.TryGetValue(region, out MasterSweep? sweep))
            {
                sweep = new MasterSweep();
                _sweeps[region] = sweep;
            }

            return sweep;
        }
    }
}
