using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Partie récente, avec sa note si elle existe.</summary>
public class RecentGameDto
{
    private string _matchId;
    private DateOnly _date;
    private string _queueLabel;
    private ChampionDto _champion;
    private ChampionDto _opponent;
    private LaneRole _role;
    private string _roleLabel;
    private bool _win;
    private MatchupNoteDto? _note;

    /// <summary>Identifiant de la partie.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Jour de la partie, dans le fuseau du joueur.</summary>
    public DateOnly Date
    {
        get { return _date; }
        set { _date = value; }
    }

    /// <summary>Type de partie (ex. « Solo/Duo »).</summary>
    public string QueueLabel
    {
        get { return _queueLabel; }
        set { _queueLabel = value; }
    }

    /// <summary>Champion joué.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Adversaire de lane.</summary>
    public ChampionDto Opponent
    {
        get { return _opponent; }
        set { _opponent = value; }
    }

    /// <summary>Rôle joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Libellé du rôle.</summary>
    public string RoleLabel
    {
        get { return _roleLabel; }
        set { _roleLabel = value; }
    }

    /// <summary>Résultat.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Note écrite sur cette partie ; <c>null</c> s'il n'y en a pas.</summary>
    public MatchupNoteDto? Note
    {
        get { return _note; }
        set { _note = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public RecentGameDto()
    {
        _matchId = string.Empty;
        _date = DateOnly.MinValue;
        _queueLabel = string.Empty;
        _champion = new ChampionDto();
        _opponent = new ChampionDto();
        _role = LaneRole.Top;
        _roleLabel = string.Empty;
        _win = false;
        _note = null;
    }
}
