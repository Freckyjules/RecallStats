namespace RecallStats.Application.LiveGame;

/// <summary>Tri des modes de jeu annoncés par le client : pris en charge, signalés ou ignorés.</summary>
public static class LiveGameModes
{
    // Solo/Duo, Flex et normales sont toutes « CLASSIC » pour le client en jeu ; Swiftplay a son propre nom.
    private static readonly IReadOnlySet<string> _laneModes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CLASSIC", "SWIFTPLAY" };

    private static readonly IReadOnlySet<string> _ignoredModes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "PRACTICETOOL", "TUTORIAL", "TUTORIAL_MODULE_1", "TUTORIAL_MODULE_2", "TUTORIAL_MODULE_3"
    };

    /// <summary>Indique un mode joué sur une lane, avec un matchup.</summary>
    /// <param name="gameMode">Mode annoncé par le client (ex. <c>CLASSIC</c>).</param>
    /// <returns><c>true</c> si le mode est pris en charge.</returns>
    public static bool IsSupported(string gameMode) => _laneModes.Contains(gameMode);

    /// <summary>Indique ce qui n'est pas une vraie partie : outil d'entraînement ou tutoriel.</summary>
    /// <param name="gameMode">Mode annoncé par le client.</param>
    /// <returns><c>true</c> s'il faut faire comme si rien n'était en cours.</returns>
    public static bool IsIgnored(string gameMode) => _ignoredModes.Contains(gameMode);
}
