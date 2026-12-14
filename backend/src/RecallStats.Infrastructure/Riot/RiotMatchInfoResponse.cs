using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Partie <c>info</c> d'une réponse Match-v5.</summary>
public class RiotMatchInfoResponse
{
    private int _queueId;
    private long _gameCreation;
    private long? _gameEndTimestamp;
    private string _gameVersion;
    private List<RiotMatchParticipantResponse> _participants;
    private long _gameDuration;

    /// <summary>Identifiant de la file (420 Solo/Duo, 440 Flex).</summary>
    [JsonPropertyName("queueId")]
    public int QueueId
    {
        get { return _queueId; }
        set { _queueId = value; }
    }

    /// <summary>Création de la partie, en millisecondes depuis 1970.</summary>
    [JsonPropertyName("gameCreation")]
    public long GameCreation
    {
        get { return _gameCreation; }
        set { _gameCreation = value; }
    }

    /// <summary>Fin de la partie, en millisecondes depuis 1970 ; absente des parties anciennes.</summary>
    [JsonPropertyName("gameEndTimestamp")]
    public long? GameEndTimestamp
    {
        get { return _gameEndTimestamp; }
        set { _gameEndTimestamp = value; }
    }

    /// <summary>Version complète du jeu (ex. <c>16.24.846.9498</c>).</summary>
    [JsonPropertyName("gameVersion")]
    public string GameVersion
    {
        get { return _gameVersion; }
        set { _gameVersion = value; }
    }

    /// <summary>Les dix joueurs de la partie.</summary>
    [JsonPropertyName("participants")]
    public List<RiotMatchParticipantResponse> Participants
    {
        get { return _participants; }
        set { _participants = value; }
    }

    /// <summary>Durée de la partie, en secondes ; en millisecondes pour les parties anciennes, sans heure de fin.</summary>
    [JsonPropertyName("gameDuration")]
    public long GameDuration
    {
        get { return _gameDuration; }
        set { _gameDuration = value; }
    }

    /// <summary>Initialise une partie vide, pour la désérialisation.</summary>
    public RiotMatchInfoResponse()
    {
        _queueId = 0;
        _gameCreation = 0;
        _gameEndTimestamp = null;
        _gameVersion = string.Empty;
        _participants = new List<RiotMatchParticipantResponse>();
        _gameDuration = 0;
    }
}
