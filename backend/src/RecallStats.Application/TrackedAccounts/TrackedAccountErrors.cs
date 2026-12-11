using RecallStats.Application.Common;

namespace RecallStats.Application.TrackedAccounts;

/// <summary>Erreurs métier liées au compte suivi.</summary>
public static class TrackedAccountErrors
{
    /// <summary>Le Riot ID est mal formé, inconnu, ou le compte n'a jamais joué sur le serveur choisi.</summary>
    public static readonly Error PlayerNotFound =
        Error.NotFound("TrackedAccount.PlayerNotFound", "Aucun joueur trouvé avec ce Riot ID sur ce serveur");

    /// <summary>Aucun compte n'a encore été déclaré.</summary>
    public static readonly Error NoneTracked =
        Error.NotFound("TrackedAccount.NoneTracked", "Aucun compte n'est suivi");

    /// <summary>Le serveur demandé ne fait pas partie des serveurs proposés.</summary>
    public static readonly Error UnknownRegion =
        Error.Validation("TrackedAccount.UnknownRegion", "Ce serveur n'existe pas");
}
