namespace RecallStats.Application.Dtos;

/// <summary>Kill entre le joueur et son adversaire de lane.</summary>
public class LaneDuelKillDto
{
    private int _atSeconds;
    private bool _byPlayer;
    private bool _isSolo;

    /// <summary>Moment du kill, en secondes de partie.</summary>
    public int AtSeconds
    {
        get { return _atSeconds; }
        set { _atSeconds = value; }
    }

    /// <summary>Le joueur a tué son adversaire ; sinon c'est l'adversaire qui l'a tué.</summary>
    public bool ByPlayer
    {
        get { return _byPlayer; }
        set { _byPlayer = value; }
    }

    /// <summary>Personne n'a aidé le tueur : un vrai un contre un.</summary>
    public bool IsSolo
    {
        get { return _isSolo; }
        set { _isSolo = value; }
    }

    /// <summary>Initialise un kill vide.</summary>
    public LaneDuelKillDto()
    {
        _atSeconds = 0;
        _byPlayer = false;
        _isSolo = false;
    }
}
