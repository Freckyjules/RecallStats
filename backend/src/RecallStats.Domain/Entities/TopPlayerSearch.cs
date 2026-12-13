using RecallStats.Domain.Enums;

namespace RecallStats.Domain.Entities;

/// <summary>Matchup dont les parties des meilleurs joueurs sont cherchées, gardé pour continuer après un redémarrage.</summary>
public class TopPlayerSearch
{
    private int _id;
    private string _championId;
    private int _championKey;
    private string _opponentId;
    private LaneRole _role;
    private DateTimeOffset _requestedAt;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Champion joué par les spécialistes.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Numéro Riot de ce champion.</summary>
    public int ChampionKey
    {
        get { return _championKey; }
        set { _championKey = value; }
    }

    /// <summary>Champion adverse.</summary>
    public string OpponentId
    {
        get { return _opponentId; }
        set { _opponentId = value; }
    }

    /// <summary>Rôle.</summary>
    public LaneRole Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Dernière fois que le matchup a été ouvert, à une heure près.</summary>
    public DateTimeOffset RequestedAt
    {
        get { return _requestedAt; }
        set { _requestedAt = value; }
    }

    /// <summary>Initialise une recherche vide.</summary>
    public TopPlayerSearch()
    {
        _id = 0;
        _championId = string.Empty;
        _championKey = 0;
        _opponentId = string.Empty;
        _role = default;
        _requestedAt = DateTimeOffset.MinValue;
    }
}
