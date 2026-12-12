using RecallStats.Application.Dtos;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Fausse application PC : lit la partie qu'on lui donne, comme l'application Electron lit le jeu.</summary>
public class FakePcApplication
{
    private LiveClientGameDto? _game;
    private bool _isOpen;

    /// <summary>Partie ouverte dans le jeu ; <c>null</c> si le jeu est fermé ou en sélection des champions.</summary>
    public LiveClientGameDto? Game
    {
        get { return _game; }
        set { _game = value; }
    }

    /// <summary>Indique que l'application est ouverte sur le PC ; sinon RecallStats est regardé dans un navigateur.</summary>
    public bool IsOpen
    {
        get { return _isOpen; }
        set { _isOpen = value; }
    }

    /// <summary>Initialise une application ouverte, jeu fermé.</summary>
    public FakePcApplication()
    {
        _game = null;
        _isOpen = true;
    }

    /// <summary>Lit la partie ouverte dans le jeu.</summary>
    /// <returns>La partie, ou <c>null</c> sans partie ou sans application PC.</returns>
    public LiveClientGameDto? ReadGame() => _isOpen ? _game : null;
}
