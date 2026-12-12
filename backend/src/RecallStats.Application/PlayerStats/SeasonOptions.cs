namespace RecallStats.Application.PlayerStats;

/// <summary>Configuration de la saison en cours (section <c>Season</c>) ; Riot n'en fournit pas la date de début.</summary>
public class SeasonOptions
{
    private DateOnly _start;

    /// <summary>Premier jour de la saison classée en cours, à mettre à jour à chaque nouvelle saison.</summary>
    public DateOnly Start
    {
        get { return _start; }
        set { _start = value; }
    }

    /// <summary>Initialise une saison sans date, refusée au démarrage.</summary>
    public SeasonOptions()
    {
        _start = DateOnly.MinValue;
    }
}
