namespace RecallStats.Application.Common;

/// <summary>Nature d'une erreur métier, traduite en code HTTP par l'API.</summary>
public enum ErrorType
{
    /// <summary>Aucune erreur : utilisé par un résultat en succès.</summary>
    None,

    /// <summary>La demande est mal formée ou contient une valeur refusée.</summary>
    Validation,

    /// <summary>L'appelant n'est pas authentifié.</summary>
    Unauthorized,

    /// <summary>L'appelant n'a pas le droit de faire cette action.</summary>
    Forbidden,

    /// <summary>La ressource demandée n'existe pas.</summary>
    NotFound,

    /// <summary>La demande entre en conflit avec l'état actuel.</summary>
    Conflict
}
