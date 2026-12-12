using RecallStats.Application.LiveGame;

namespace RecallStats.Application.Dtos;

/// <summary>Partie en cours du compte suivi, prête à afficher.</summary>
public class LiveGameDto
{
    private LiveGameStatus _status;
    private ChampionDto? _champion;
    private string? _otherRiotId;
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
        _notePrompt = null;
    }
}
