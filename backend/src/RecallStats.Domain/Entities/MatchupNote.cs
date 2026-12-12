using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Note personnelle sur un matchup dans un rôle, rattachée à un compte.</summary>
public class MatchupNote
{
    private int _id;
    private string _puuid;
    private string _championId;
    private string _opponentId;
    private LaneRole _role;
    private string _text;
    private DateTimeOffset _occurredAt;
    private string? _matchId;
    private bool? _win;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Compte auquel la note appartient.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Champion du joueur, identifiant Riot.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Champion adverse, identifiant Riot.</summary>
    public string OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Rôle dans lequel le matchup est joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Texte de la note.</summary>
    public string Text
    {
        get { return _text; }
        set { _text = value; }
    }

    /// <summary>Fin de la partie notée, ou moment d'écriture d'une note libre ; c'est lui qui date et classe la note.</summary>
    public DateTimeOffset OccurredAt
    {
        get { return _occurredAt; }
        set { _occurredAt = value; }
    }

    /// <summary>Partie notée, une seule note par partie ; <c>null</c> pour une note libre.</summary>
    public string? MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Résultat de la partie notée ; <c>null</c> pour une note libre.</summary>
    public bool? Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Initialise une note vide.</summary>
    public MatchupNote()
    {
        _id = 0;
        _puuid = string.Empty;
        _championId = string.Empty;
        _opponentId = string.Empty;
        _role = LaneRole.Top;
        _text = string.Empty;
        _occurredAt = DateTimeOffset.MinValue;
        _matchId = null;
        _win = null;
    }
}
