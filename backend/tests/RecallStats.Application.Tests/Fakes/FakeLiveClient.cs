using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Faux client de jeu : annonce la partie qu'on lui donne.</summary>
public class FakeLiveClient : ILiveClient
{
    private LiveClientGameDto? _game;

    /// <summary>Partie ouverte dans le jeu ; <c>null</c> si le jeu est fermé ou en sélection des champions.</summary>
    public LiveClientGameDto? Game
    {
        get { return _game; }
        set { _game = value; }
    }

    /// <summary>Initialise un jeu fermé.</summary>
    public FakeLiveClient()
    {
        _game = null;
    }

    /// <inheritdoc />
    public Task<LiveClientGameDto?> GetGameAsync(CancellationToken ct) => Task.FromResult(_game);
}
