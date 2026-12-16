namespace RecallStats.Application.Dtos;

/// <summary>Bilan d'un champion sur la période.</summary>
public class ChampionStatsRowDto
{
    private ChampionDto _champion;
    private int _games;
    private int _wins;
    private int _losses;
    private double _winRate;

    /// <summary>Champion joué, avec son nom français et son portrait.</summary>
    public ChampionDto Champion
    {
        get { return _champion; }
        set { _champion = value; }
    }

    /// <summary>Nombre de parties, remakes exclus.</summary>
    public int Games
    {
        get { return _games; }
        set { _games = value; }
    }

    /// <summary>Nombre de victoires.</summary>
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Nombre de défaites.</summary>
    public int Losses
    {
        get { return _losses; }
        set { _losses = value; }
    }

    /// <summary>Pourcentage de victoires, arrondi à un chiffre après la virgule.</summary>
    public double WinRate
    {
        get { return _winRate; }
        set { _winRate = value; }
    }

    /// <summary>Initialise un bilan vide.</summary>
    public ChampionStatsRowDto()
    {
        _champion = new ChampionDto();
        _games = 0;
        _wins = 0;
        _losses = 0;
        _winRate = 0;
    }
}
