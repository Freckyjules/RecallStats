using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Rang d'un joueur relevé par l'application à un moment donné ; Riot ne garde pas l'historique des LP.</summary>
public class RankSnapshot
{
    private int _id;
    private string _puuid;
    private RankedQueue _queue;
    private string _tier;
    private string _division;
    private int _leaguePoints;
    private DateTimeOffset _recordedAt;
    private string? _matchId;
    private bool? _win;
    private string? _championName;
    private bool _isImported;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant Riot du joueur.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>File concernée.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Palier au format Riot (ex. <c>GOLD</c>).</summary>
    public string Tier
    {
        get { return _tier; }
        set { _tier = value; }
    }

    /// <summary>Division au format Riot (ex. <c>II</c>).</summary>
    public string Division
    {
        get { return _division; }
        set { _division = value; }
    }

    /// <summary>Points de ligue au moment du relevé.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Moment du relevé.</summary>
    public DateTimeOffset RecordedAt
    {
        get { return _recordedAt; }
        set { _recordedAt = value; }
    }

    /// <summary>Dernière partie jouée avant le relevé, si elle est connue.</summary>
    public string? MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Résultat de cette partie, si elle est connue.</summary>
    public bool? Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Champion joué dans cette partie, si elle est connue.</summary>
    public string? ChampionName
    {
        get { return _championName; }
        set { _championName = value; }
    }

    /// <summary>Relevé repris d'un historique extérieur, qu'un nouvel import remplace.</summary>
    public bool IsImported
    {
        get { return _isImported; }
        set { _isImported = value; }
    }

    /// <summary>Initialise un relevé vide.</summary>
    public RankSnapshot()
    {
        _id = 0;
        _puuid = string.Empty;
        _queue = RankedQueue.SoloDuo;
        _tier = string.Empty;
        _division = string.Empty;
        _leaguePoints = 0;
        _recordedAt = DateTimeOffset.MinValue;
        _matchId = null;
        _win = null;
        _championName = null;
        _isImported = false;
    }
}
