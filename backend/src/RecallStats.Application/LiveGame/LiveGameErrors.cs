using RecallStats.Application.Common;

namespace RecallStats.Application.LiveGame;

/// <summary>Erreurs métier liées à la partie en cours.</summary>
public static class LiveGameErrors
{
    /// <summary>Aucune partie prise en charge n'est en cours.</summary>
    public static readonly Error NotInGame =
        Error.Conflict("LiveGame.NotInGame", "Aucune partie n'est en cours");

    /// <summary>Le champion choisi ne joue pas dans l'équipe ennemie.</summary>
    public static readonly Error UnknownOpponent =
        Error.Validation("LiveGame.UnknownOpponent", "Ce champion n'est pas dans l'équipe ennemie");

    /// <summary>Ni le jeu ni le joueur n'ont donné le rôle.</summary>
    public static readonly Error MissingRole =
        Error.Validation("LiveGame.MissingRole", "Choisissez d'abord votre rôle");
}
