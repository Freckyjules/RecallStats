using RecallStats.Application.Interfaces;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Faux compteur d'appels, plein ou vide au choix.</summary>
public class FakeRiotCallBudget : IRiotCallBudget
{
    private bool _hasRoom;
    private bool _canSearch;

    /// <summary>Indique s'il reste des appels.</summary>
    public bool HasRoom
    {
        get { return _hasRoom; }
        set { _hasRoom = value; }
    }

    /// <summary>Indique s'il reste des appels pour chercher d'autres parties.</summary>
    public bool CanSearch
    {
        get { return _canSearch; }
        set { _canSearch = value; }
    }

    /// <summary>Initialise un compteur qui laisse tout passer.</summary>
    public FakeRiotCallBudget()
    {
        _hasRoom = true;
        _canSearch = true;
    }

    /// <inheritdoc />
    public bool CanSearchMatches(string region) => _hasRoom && _canSearch;

    /// <inheritdoc />
    public bool CanReadItems(string region) => _hasRoom;

    /// <inheritdoc />
    public bool CanSweepMatches(string region) => _hasRoom && _canSearch;

    /// <inheritdoc />
    public bool CanReadPlayers(string region) => _hasRoom;
}
