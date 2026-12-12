using RecallStats.Application.Common;

namespace RecallStats.Application.MatchupNotes;

/// <summary>Erreurs métier liées aux notes de matchup.</summary>
public static class MatchupNoteErrors
{
    /// <summary>Une note sans texte n'est pas enregistrée.</summary>
    public static readonly Error Empty =
        Error.Validation("MatchupNote.Empty", "Une note vide n'est pas enregistrée");

    /// <summary>La note n'existe pas, ou appartient à un autre compte.</summary>
    public static readonly Error NotFound =
        Error.NotFound("MatchupNote.NotFound", "Cette note n'existe plus");

    /// <summary>La partie n'est pas connue de l'application.</summary>
    public static readonly Error MatchNotFound =
        Error.NotFound("MatchupNote.MatchNotFound", "Cette partie n'est pas encore connue de l'application");

    /// <summary>La partie n'a pas d'adversaire de lane identifié.</summary>
    public static readonly Error UnknownMatchup =
        Error.Validation("MatchupNote.UnknownMatchup", "L'adversaire de cette partie est inconnu");

    /// <summary>Un des deux champions n'existe pas.</summary>
    public static readonly Error UnknownChampion =
        Error.Validation("Matchup.UnknownChampion", "Ce champion n'existe pas");

    /// <summary>La partie a déjà sa note.</summary>
    public static readonly Error AlreadyWritten =
        Error.Conflict("MatchupNote.AlreadyWritten", "Cette partie a déjà une note");

    /// <summary>La suppression doit être confirmée par le joueur.</summary>
    public static readonly Error ConfirmationRequired =
        Error.Conflict("MatchupNote.ConfirmationRequired", "Supprimer cette note ?");
}
