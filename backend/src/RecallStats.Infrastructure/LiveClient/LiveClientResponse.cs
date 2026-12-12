namespace RecallStats.Infrastructure.LiveClient;

/// <summary>Réponse de l'API locale du jeu ; seuls les champs utiles sont lus.</summary>
public class LiveClientResponse
{
    private LiveClientActivePlayerResponse? _activePlayer;
    private List<LiveClientPlayerResponse> _allPlayers;
    private LiveClientGameDataResponse _gameData;

    /// <summary>Joueur de cette machine ; sans identité en spectateur.</summary>
    public LiveClientActivePlayerResponse? ActivePlayer
    {
        get { return _activePlayer; }
        set { _activePlayer = value; }
    }

    /// <summary>Joueurs de la partie.</summary>
    public List<LiveClientPlayerResponse> AllPlayers
    {
        get { return _allPlayers; }
        set { _allPlayers = value; }
    }

    /// <summary>Informations générales.</summary>
    public LiveClientGameDataResponse GameData
    {
        get { return _gameData; }
        set { _gameData = value; }
    }

    /// <summary>Initialise une réponse vide, pour la désérialisation.</summary>
    public LiveClientResponse()
    {
        _activePlayer = null;
        _allPlayers = new List<LiveClientPlayerResponse>();
        _gameData = new LiveClientGameDataResponse();
    }
}
