namespace RecallStats.Application.Dtos;

/// <summary>Proposition d'écrire une note sur la partie qui vient de se terminer.</summary>
public class NotePromptDto
{
    private ChampionDto _champion;
    private DateTimeOffset _gameStartedAt;
    private RecentGameDto? _game;

    /// <summary>Champion joué.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Début de la partie.</summary>
    public DateTimeOffset GameStartedAt
    {
        get { return _gameStartedAt; }
        set { _gameStartedAt = value; }
    }

    /// <summary>La partie une fois publiée par Riot ; <c>null</c> pendant la minute environ que cela prend.</summary>
    public RecentGameDto? Game
    {
        get { return _game; }
        set { _game = value; }
    }

    /// <summary>Initialise une proposition vide.</summary>
    public NotePromptDto()
    {
        _champion = new ChampionDto();
        _gameStartedAt = DateTimeOffset.MinValue;
        _game = null;
    }
}
