using System.Text.Json.Serialization;

namespace RecallStats.Infrastructure.Riot;

/// <summary>Un joueur d'une partie Match-v5.</summary>
public class RiotMatchParticipantResponse
{
    private string _puuid;
    private int _teamId;
    private bool _win;
    private bool _gameEndedInEarlySurrender;
    private string _teamPosition;
    private string _championName;

    /// <summary>Identifiant Riot du joueur.</summary>
    [JsonPropertyName("puuid")]
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Équipe du joueur (100 ou 200).</summary>
    [JsonPropertyName("teamId")]
    public int TeamId
    {
        get { return _teamId; }
        set { _teamId = value; }
    }

    /// <summary>Indique que l'équipe du joueur a gagné.</summary>
    [JsonPropertyName("win")]
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Indique une partie annulée en remake.</summary>
    [JsonPropertyName("gameEndedInEarlySurrender")]
    public bool GameEndedInEarlySurrender
    {
        get { return _gameEndedInEarlySurrender; }
        set { _gameEndedInEarlySurrender = value; }
    }

    /// <summary>Rôle joué, après les échanges de rôle (ex. <c>MIDDLE</c>).</summary>
    [JsonPropertyName("teamPosition")]
    public string TeamPosition
    {
        get { return _teamPosition; }
        set { _teamPosition = value; }
    }

    /// <summary>Champion joué.</summary>
    [JsonPropertyName("championName")]
    public string ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Initialise un joueur vide, pour la désérialisation.</summary>
    public RiotMatchParticipantResponse()
    {
        _puuid = string.Empty;
        _teamId = 0;
        _win = false;
        _gameEndedInEarlySurrender = false;
        _teamPosition = string.Empty;
        _championName = string.Empty;
    }
}
