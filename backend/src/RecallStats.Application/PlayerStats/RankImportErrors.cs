using RecallStats.Application.Common;

namespace RecallStats.Application.PlayerStats;

/// <summary>Erreurs métier de l'import d'un historique de rang.</summary>
public static class RankImportErrors
{
    /// <summary>Un palier ou une division n'existe pas.</summary>
    public static readonly Error UnknownRank =
        Error.Validation("RankImport.UnknownRank", "L'historique contient un rang inconnu");
}
