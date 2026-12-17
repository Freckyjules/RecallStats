using RecallStats.Application.Dtos;

namespace RecallStats.Application.Debriefs;

/// <summary>Les huit critères de l'évaluation, rangés par groupe dans l'ordre de l'écran.</summary>
public static class DebriefCriteria
{
    /// <summary>Clé du début de lane.</summary>
    public const string EarlyLane = "earlyLane";

    /// <summary>Clé de la phase avant le niveau 6.</summary>
    public const string PreSix = "preSix";

    /// <summary>Clé de la phase après le niveau 6.</summary>
    public const string PostSix = "postSix";

    /// <summary>Clé de la gestion des vagues.</summary>
    public const string WaveManagement = "waveManagement";

    /// <summary>Clé des engagements.</summary>
    public const string AllIn = "allIn";

    /// <summary>Clé des combats d'équipe.</summary>
    public const string Teamfights = "teamfights";

    /// <summary>Clé du scaling.</summary>
    public const string Scaling = "scaling";

    /// <summary>Clé du plaisir de jeu.</summary>
    public const string Enjoyment = "enjoyment";

    /// <summary>Décrit les critères pour l'écran, dans l'ordre.</summary>
    /// <returns>Les huit critères.</returns>
    public static List<DebriefCriterionDto> Describe()
    {
        return new List<DebriefCriterionDto>
        {
            Criterion(EarlyLane, "Phase de lane", "Début de lane", "Niveaux 1 à 3"),
            Criterion(PreSix, "Phase de lane", "Avant le niveau 6", "Niveaux 3 à 5"),
            Criterion(PostSix, "Phase de lane", "Après le niveau 6", "Niveau 6 et plus"),
            Criterion(WaveManagement, "Phase de lane", "Gestion des vagues", null),
            Criterion(AllIn, "Combat", "Engagements", "All-in en un contre un"),
            Criterion(Teamfights, "Combat", "Combats d'équipe", null),
            Criterion(Scaling, "Fin de partie", "Scaling", "Objets complets, 30 min et plus"),
            Criterion(Enjoyment, "Ressenti", "Plaisir de jeu", null)
        };
    }

    private static DebriefCriterionDto Criterion(string key, string group, string label, string? hint)
    {
        return new DebriefCriterionDto { Key = key, Group = group, Label = label, Hint = hint };
    }
}
