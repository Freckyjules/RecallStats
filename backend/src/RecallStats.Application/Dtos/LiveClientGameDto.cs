namespace RecallStats.Application.Dtos;

/// <summary>Partie ouverte dans le jeu sur cette machine, telle que le client la décrit.</summary>
public class LiveClientGameDto
{
    private string _gameMode;
    private double _gameTimeSeconds;
    private string? _activeRiotId;
    private List<LiveClientPlayerDto> _players;

    /// <summary>Mode annoncé par le client (ex. <c>CLASSIC</c>, <c>ARAM</c>, <c>PRACTICETOOL</c>).</summary>
    public string GameMode
    {
        get { return _gameMode; }
        set { _gameMode = value; }
    }

    /// <summary>Temps écoulé depuis le début de la partie, en secondes.</summary>
    public double GameTimeSeconds
    {
        get { return _gameTimeSeconds; }
        set { _gameTimeSeconds = value; }
    }

    /// <summary>Riot ID du joueur de cette machine ; <c>null</c> en spectateur ou dans un replay.</summary>
    public string? ActiveRiotId
    {
        get { return _activeRiotId; }
        set { _activeRiotId = value; }
    }

    /// <summary>Les joueurs de la partie.</summary>
    public List<LiveClientPlayerDto> Players
    {
        get { return _players; }
        set { _players = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public LiveClientGameDto()
    {
        _gameMode = string.Empty;
        _gameTimeSeconds = 0;
        _activeRiotId = null;
        _players = new List<LiveClientPlayerDto>();
    }
}
