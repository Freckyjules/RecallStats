namespace RecallStats.Application.Dtos;

/// <summary>Relevé d'une minute de la partie pour le joueur et son adversaire de lane.</summary>
public class LaneDuelFrameDto
{
    private int _minute;
    private int _playerLevel;
    private int _playerCreepScore;
    private int _opponentCreepScore;

    /// <summary>Minute de la partie, 0 au lancement.</summary>
    public int Minute
    {
        get { return _minute; }
        set { _minute = value; }
    }

    /// <summary>Niveau du joueur.</summary>
    public int PlayerLevel
    {
        get { return _playerLevel; }
        set { _playerLevel = value; }
    }

    /// <summary>Sbires et monstres tués par le joueur.</summary>
    public int PlayerCreepScore
    {
        get { return _playerCreepScore; }
        set { _playerCreepScore = value; }
    }

    /// <summary>Sbires et monstres tués par l'adversaire.</summary>
    public int OpponentCreepScore
    {
        get { return _opponentCreepScore; }
        set { _opponentCreepScore = value; }
    }

    /// <summary>Initialise un relevé vide.</summary>
    public LaneDuelFrameDto()
    {
        _minute = 0;
        _playerLevel = 1;
        _playerCreepScore = 0;
        _opponentCreepScore = 0;
    }
}
