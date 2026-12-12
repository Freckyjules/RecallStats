namespace RecallStats.Api.BackgroundTasks;

/// <summary>Configuration du relevé automatique du rang (section <c>RankSurvey</c>).</summary>
public class RankSurveyOptions
{
    /// <summary>Nom de la section de configuration.</summary>
    public const string SectionName = "RankSurvey";

    private int _intervalMinutes;

    /// <summary>Temps entre deux vérifications, en minutes ; plus court qu'une partie, pour que chacune ait son point.</summary>
    public int IntervalMinutes
    {
        get { return _intervalMinutes; }
        set { _intervalMinutes = value; }
    }

    /// <summary>Initialise une vérification toutes les 5 minutes.</summary>
    public RankSurveyOptions()
    {
        _intervalMinutes = 5;
    }
}
