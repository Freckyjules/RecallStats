using RecallStats.Application.Dtos;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>État des débriefs d'un scénario : le dernier débrief affiché et la partie qu'il concerne.</summary>
public class DebriefState
{
    private DebriefDto? _displayed;
    private string _matchId;
    private SaveDebriefRequestDto _draft;
    private HashSet<string> _touched;

    /// <summary>Dernier débrief affiché.</summary>
    public DebriefDto? Displayed
    {
        get { return _displayed; }
        set { _displayed = value; }
    }

    /// <summary>Partie du débrief en cours.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Débrief en cours de saisie, envoyé à l'enregistrement.</summary>
    public SaveDebriefRequestDto Draft
    {
        get { return _draft; }
        set { _draft = value; }
    }

    /// <summary>Critères notés ou effacés par le joueur, par leur nom à l'écran.</summary>
    public HashSet<string> Touched
    {
        get { return _touched; }
        set { _touched = value; }
    }

    /// <summary>Initialise un état vide.</summary>
    public DebriefState()
    {
        _displayed = null;
        _matchId = string.Empty;
        _draft = new SaveDebriefRequestDto();
        _touched = new HashSet<string>();
    }
}
