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
    private int _kills;
    private int _deaths;
    private int _assists;
    private int _totalMinionsKilled;
    private int _neutralMinionsKilled;
    private int _item0;
    private int _item1;
    private int _item2;
    private int _item3;
    private int _item4;
    private int _item5;
    private int _item6;
    private int _summoner1Id;
    private int _summoner2Id;
    private RiotMatchPerksResponse _perks;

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

    /// <summary>Champions ennemis tués.</summary>
    [JsonPropertyName("kills")]
    public int Kills
    {
        get { return _kills; }
        set { _kills = value; }
    }

    /// <summary>Morts.</summary>
    [JsonPropertyName("deaths")]
    public int Deaths
    {
        get { return _deaths; }
        set { _deaths = value; }
    }

    /// <summary>Assistances.</summary>
    [JsonPropertyName("assists")]
    public int Assists
    {
        get { return _assists; }
        set { _assists = value; }
    }

    /// <summary>Sbires tués.</summary>
    [JsonPropertyName("totalMinionsKilled")]
    public int TotalMinionsKilled
    {
        get { return _totalMinionsKilled; }
        set { _totalMinionsKilled = value; }
    }

    /// <summary>Monstres tués.</summary>
    [JsonPropertyName("neutralMinionsKilled")]
    public int NeutralMinionsKilled
    {
        get { return _neutralMinionsKilled; }
        set { _neutralMinionsKilled = value; }
    }

    /// <summary>Objet de l'emplacement 1 en fin de partie ; 0 s'il est vide.</summary>
    [JsonPropertyName("item0")]
    public int Item0
    {
        get { return _item0; }
        set { _item0 = value; }
    }

    /// <summary>Objet de l'emplacement 2 en fin de partie ; 0 s'il est vide.</summary>
    [JsonPropertyName("item1")]
    public int Item1
    {
        get { return _item1; }
        set { _item1 = value; }
    }

    /// <summary>Objet de l'emplacement 3 en fin de partie ; 0 s'il est vide.</summary>
    [JsonPropertyName("item2")]
    public int Item2
    {
        get { return _item2; }
        set { _item2 = value; }
    }

    /// <summary>Objet de l'emplacement 4 en fin de partie ; 0 s'il est vide.</summary>
    [JsonPropertyName("item3")]
    public int Item3
    {
        get { return _item3; }
        set { _item3 = value; }
    }

    /// <summary>Objet de l'emplacement 5 en fin de partie ; 0 s'il est vide.</summary>
    [JsonPropertyName("item4")]
    public int Item4
    {
        get { return _item4; }
        set { _item4 = value; }
    }

    /// <summary>Objet de l'emplacement 6 en fin de partie ; 0 s'il est vide.</summary>
    [JsonPropertyName("item5")]
    public int Item5
    {
        get { return _item5; }
        set { _item5 = value; }
    }

    /// <summary>Relique portée en fin de partie.</summary>
    [JsonPropertyName("item6")]
    public int Item6
    {
        get { return _item6; }
        set { _item6 = value; }
    }

    /// <summary>Premier sort d'invocateur.</summary>
    [JsonPropertyName("summoner1Id")]
    public int Summoner1Id
    {
        get { return _summoner1Id; }
        set { _summoner1Id = value; }
    }

    /// <summary>Second sort d'invocateur.</summary>
    [JsonPropertyName("summoner2Id")]
    public int Summoner2Id
    {
        get { return _summoner2Id; }
        set { _summoner2Id = value; }
    }

    /// <summary>Runes choisies.</summary>
    [JsonPropertyName("perks")]
    public RiotMatchPerksResponse Perks
    {
        get { return _perks; }
        set { _perks = value; }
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
        _kills = 0;
        _deaths = 0;
        _assists = 0;
        _totalMinionsKilled = 0;
        _neutralMinionsKilled = 0;
        _item0 = 0;
        _item1 = 0;
        _item2 = 0;
        _item3 = 0;
        _item4 = 0;
        _item5 = 0;
        _item6 = 0;
        _summoner1Id = 0;
        _summoner2Id = 0;
        _perks = new RiotMatchPerksResponse();
    }
}
