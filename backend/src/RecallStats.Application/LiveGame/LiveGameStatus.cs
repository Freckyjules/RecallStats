namespace RecallStats.Application.LiveGame;

/// <summary>Situation de la partie en cours, qui décide de l'écran affiché.</summary>
public enum LiveGameStatus
{
    /// <summary>Aucune partie à suivre : « En attente d'une partie ».</summary>
    Waiting,

    /// <summary>Le compte suivi joue une partie prise en charge.</summary>
    InGame,

    /// <summary>Le compte suivi joue un mode sans matchup de lane (ARAM, Arena…).</summary>
    UnsupportedMode,

    /// <summary>La partie est jouée avec un autre compte que le compte suivi.</summary>
    OtherAccount
}
