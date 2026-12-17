using RecallStats.Application.Common;

namespace RecallStats.Application.Debriefs;

/// <summary>Erreurs métier liées aux débriefs de partie.</summary>
public static class DebriefErrors
{
    /// <summary>La partie n'est pas connue de l'application.</summary>
    public static readonly Error MatchNotFound =
        Error.NotFound("Debrief.MatchNotFound", "Cette partie n'est pas encore connue de l'application");

    /// <summary>La partie n'a pas d'adversaire de lane : il n'y a pas de matchup à débriefer.</summary>
    public static readonly Error UnknownMatchup =
        Error.Validation("Debrief.UnknownMatchup", "Cette partie n'a pas d'adversaire de lane identifié");

    /// <summary>Un débrief sans aucune note ni point clé n'est pas enregistré.</summary>
    public static readonly Error Empty =
        Error.Validation("Debrief.Empty", "Note au moins un critère ou écris un point clé à retenir");

    /// <summary>Une note sort de l'échelle de 0 à 5.</summary>
    public static readonly Error InvalidRating =
        Error.Validation("Debrief.InvalidRating", "Une note va de 0 à 5");

    /// <summary>La partie a déjà son débrief.</summary>
    public static readonly Error AlreadySaved =
        Error.Conflict("Debrief.AlreadySaved", "Le débrief de cette partie est déjà enregistré");
}
