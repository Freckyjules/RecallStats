namespace RecallStats.Infrastructure.LiveClient;

/// <summary>Informations générales de la partie, dans la réponse du jeu.</summary>
public class LiveClientGameDataResponse
{
    private string _gameMode;
    private double _gameTime;

    /// <summary>Mode de jeu (ex. <c>CLASSIC</c>).</summary>
    public string GameMode
    {
        get { return _gameMode; }
        set { _gameMode = value; }
    }

    /// <summary>Temps de jeu écoulé, en secondes.</summary>
    public double GameTime
    {
        get { return _gameTime; }
        set { _gameTime = value; }
    }

    /// <summary>Initialise des informations vides, pour la désérialisation.</summary>
    public LiveClientGameDataResponse()
    {
        _gameMode = string.Empty;
        _gameTime = 0;
    }
}
