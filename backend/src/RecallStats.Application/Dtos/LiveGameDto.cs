using RecallStats.Application.LiveGame;

namespace RecallStats.Application.Dtos;

/// <summary>Partie en cours du compte suivi, prête à afficher.</summary>
public class LiveGameDto
{
    private LiveGameStatus _status;
    private ChampionDto? _champion;
    private string? _otherRiotId;
    private MatchupDto? _matchup;
    private List<ChampionDto> _enemies;
    private bool _needsRole;
    private List<LiveNoteDto> _recentNotes;
    private int _notesCount;
    private NotePromptDto? _notePrompt;

    /// <summary>Situation, qui décide de l'écran affiché.</summary>
    public LiveGameStatus Status
    {
        get { return _status; }
        set { _status = value; }
    }

    /// <summary>Champion joué ; <c>null</c> sans partie.</summary>
    public ChampionDto? Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Matchup contre l'adversaire de lane ; <c>null</c> tant que l'adversaire ou le rôle est inconnu.</summary>
    public MatchupDto? Matchup
    {
        get { return _matchup; }
        set { _matchup = value; }
    }

    /// <summary>Champions ennemis, parmi lesquels choisir ou corriger son adversaire ; sans aucun Riot ID.</summary>
    public List<ChampionDto> Enemies
    {
        get { return _enemies; }
        set { _enemies = value; }
    }

    /// <summary>Indique que le jeu ne donne pas le rôle : le joueur doit le choisir avec son adversaire.</summary>
    public bool NeedsRole
    {
        get { return _needsRole; }
        set { _needsRole = value; }
    }

    /// <summary>Les notes les plus récentes sur ce matchup, trois au plus ; vide sans matchup.</summary>
    public List<LiveNoteDto> RecentNotes
    {
        get { return _recentNotes; }
        set { _recentNotes = value; }
    }

    /// <summary>Nombre total de notes sur ce matchup ; au-delà des notes affichées, les autres restent accessibles.</summary>
    public int NotesCount
    {
        get { return _notesCount; }
        set { _notesCount = value; }
    }

    /// <summary>Riot ID qui joue la partie, quand ce n'est pas le compte suivi.</summary>
    public string? OtherRiotId
    {
        get { return _otherRiotId; }
        set { _otherRiotId = value; }
    }

    /// <summary>Partie qui vient de se terminer et sur laquelle écrire une note ; <c>null</c> sinon.</summary>
    public NotePromptDto? NotePrompt
    {
        get { return _notePrompt; }
        set { _notePrompt = value; }
    }

    /// <summary>Initialise une situation d'attente.</summary>
    public LiveGameDto()
    {
        _status = LiveGameStatus.Waiting;
        _champion = null;
        _otherRiotId = null;
        _matchup = null;
        _enemies = new List<ChampionDto>();
        _needsRole = false;
        _recentNotes = new List<LiveNoteDto>();
        _notesCount = 0;
        _notePrompt = null;
    }
}
