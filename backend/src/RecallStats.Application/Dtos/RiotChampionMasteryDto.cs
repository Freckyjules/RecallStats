namespace RecallStats.Application.Dtos;

/// <summary>Champion parmi les plus joués d'un joueur.</summary>
public class RiotChampionMasteryDto
{
    private int _championKey;
    private DateTimeOffset _lastPlayedAt;

    /// <summary>Numéro Riot du champion (ex. 103 pour Ahri).</summary>
    public int ChampionKey
    {
        get { return _championKey; }
        set { _championKey = value; }
    }

    /// <summary>Dernière partie avec ce champion, tous modes confondus.</summary>
    public DateTimeOffset LastPlayedAt
    {
        get { return _lastPlayedAt; }
        set { _lastPlayedAt = value; }
    }

    /// <summary>Initialise un champion vide.</summary>
    public RiotChampionMasteryDto()
    {
        _championKey = 0;
        _lastPlayedAt = DateTimeOffset.MinValue;
    }
}
