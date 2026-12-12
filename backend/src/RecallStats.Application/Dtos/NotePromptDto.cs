namespace RecallStats.Application.Dtos;

/// <summary>Proposition d'écrire une note sur la partie qui vient de se terminer.</summary>
public class NotePromptDto
{
    private ChampionDto _champion;
    private DateTimeOffset _gameStartedAt;

    /// <summary>Champion joué.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Début de la partie, pour la retrouver dans l'historique.</summary>
    public DateTimeOffset GameStartedAt
    {
        get { return _gameStartedAt; }
        set { _gameStartedAt = value; }
    }

    /// <summary>Initialise une proposition vide.</summary>
    public NotePromptDto()
    {
        _champion = new ChampionDto();
        _gameStartedAt = DateTimeOffset.MinValue;
    }
}
