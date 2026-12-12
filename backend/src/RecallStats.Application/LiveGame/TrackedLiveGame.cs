using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;

namespace RecallStats.Application.LiveGame;

/// <summary>Partie suivie en mémoire, de sa détection à sa fin.</summary>
public class TrackedLiveGame
{
    private string _puuid;
    private string _championId;
    private LaneRole? _role;
    private DateTimeOffset _startedAt;
    private DateTimeOffset _lastSeenAt;
    private List<LiveClientPlayerDto> _enemies;
    private string? _chosenOpponentId;

    /// <summary>Compte qui joue la partie.</summary>
    public string Puuid
    {
        get { return _puuid; }
        set { _puuid = value; }
    }

    /// <summary>Champion joué.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Rôle du joueur : celui du jeu, ou celui choisi à la main ; <c>null</c> s'il est inconnu.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Début de la partie, déduit du temps de jeu.</summary>
    public DateTimeOffset StartedAt
    {
        get { return _startedAt; }
        set { _startedAt = value; }
    }

    /// <summary>Dernière fois que le client a annoncé cette partie.</summary>
    public DateTimeOffset LastSeenAt
    {
        get { return _lastSeenAt; }
        set { _lastSeenAt = value; }
    }

    /// <summary>Joueurs de l'équipe ennemie.</summary>
    public List<LiveClientPlayerDto> Enemies
    {
        get { return _enemies; }
        set { _enemies = value; }
    }

    /// <summary>Adversaire choisi à la main, qui l'emporte sur celui du même rôle.</summary>
    public string? ChosenOpponentId
    {
        get { return _chosenOpponentId; }
        set { _chosenOpponentId = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public TrackedLiveGame()
    {
        _puuid = string.Empty;
        _championId = string.Empty;
        _role = null;
        _startedAt = DateTimeOffset.MinValue;
        _lastSeenAt = DateTimeOffset.MinValue;
        _enemies = new List<LiveClientPlayerDto>();
        _chosenOpponentId = null;
    }
}
