using System.ComponentModel.DataAnnotations;

namespace RecallStats.Application.Dtos;

/// <summary>Partie lue dans le jeu par l'application PC, qui l'envoie à l'API.</summary>
public class LiveClientGameDto
{
    /// <summary>Durée maximale acceptée, en secondes : bien plus longue que n'importe quelle partie.</summary>
    public const int MaxGameTimeSeconds = 86_400;

    private string _gameMode;
    private double _gameTimeSeconds;
    private string? _activeRiotId;
    private List<LiveClientPlayerDto> _players;

    /// <summary>Mode annoncé par le client (ex. <c>CLASSIC</c>, <c>ARAM</c>, <c>PRACTICETOOL</c>).</summary>
    [Required]
    [MaxLength(32)]
    public string GameMode
    {
        get { return _gameMode; }
        set { _gameMode = value; }
    }

    /// <summary>Temps écoulé depuis le début de la partie, en secondes.</summary>
    [Range(0, MaxGameTimeSeconds)]
    public double GameTimeSeconds
    {
        get { return _gameTimeSeconds; }
        set { _gameTimeSeconds = value; }
    }

    /// <summary>Riot ID du joueur du PC ; <c>null</c> en spectateur ou dans un replay.</summary>
    [MaxLength(32)]
    public string? ActiveRiotId
    {
        get { return _activeRiotId; }
        set { _activeRiotId = value; }
    }

    /// <summary>Les joueurs de la partie.</summary>
    [Required]
    [MaxLength(20)]
    public List<LiveClientPlayerDto> Players
    {
        get { return _players; }
        set { _players = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public LiveClientGameDto()
    {
        _gameMode = string.Empty;
        _gameTimeSeconds = 0;
        _activeRiotId = null;
        _players = new List<LiveClientPlayerDto>();
    }
}
