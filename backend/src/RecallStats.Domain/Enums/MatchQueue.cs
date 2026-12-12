namespace RecallStats.Domain.Enums;

/// <summary>Type de partie pris en charge par l'application : les modes joués sur une lane.</summary>
public enum MatchQueue
{
    /// <summary>Classée Solo/Duo.</summary>
    SoloDuo,

    /// <summary>Classée Flex.</summary>
    Flex,

    /// <summary>Partie normale sur la Faille de l'invocateur, quel que soit le mode de sélection.</summary>
    Normal
}
