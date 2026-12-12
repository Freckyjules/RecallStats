using RecallStats.Application.Dtos;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Notes d'un scénario : celles à l'écran et la dernière écrite.</summary>
public class NotesState
{
    private List<MatchupNoteDto> _displayed;
    private MatchupNoteDto? _focused;
    private int _lastNoteId;
    private string _lastText;
    private string _lastMatchup;
    private string _lastRole;

    /// <summary>Notes affichées à l'écran.</summary>
    public List<MatchupNoteDto> Displayed
    {
        get { return _displayed; }
        set { _displayed = value; }
    }

    /// <summary>Note dont parle la dernière étape « Alors ».</summary>
    public MatchupNoteDto? Focused
    {
        get { return _focused; }
        set { _focused = value; }
    }

    /// <summary>Dernière note écrite.</summary>
    public int LastNoteId
    {
        get { return _lastNoteId; }
        set { _lastNoteId = value; }
    }

    /// <summary>Texte gardé pour la dernière note écrite.</summary>
    public string LastText
    {
        get { return _lastText; }
        set { _lastText = value; }
    }

    /// <summary>Matchup de la dernière note écrite.</summary>
    public string LastMatchup
    {
        get { return _lastMatchup; }
        set { _lastMatchup = value; }
    }

    /// <summary>Rôle de la dernière note écrite.</summary>
    public string LastRole
    {
        get { return _lastRole; }
        set { _lastRole = value; }
    }

    /// <summary>Initialise un état sans note.</summary>
    public NotesState()
    {
        _displayed = new List<MatchupNoteDto>();
        _focused = null;
        _lastNoteId = 0;
        _lastText = string.Empty;
        _lastMatchup = "Ahri vs Zed";
        _lastRole = "Mid";
    }
}
