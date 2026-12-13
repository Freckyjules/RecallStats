namespace RecallStats.Application.TopPlayers;

/// <summary>Règles qui disent quels joueurs et quelles parties comptent.</summary>
public static class TopPlayerRules
{
    /// <summary>Nombre de patchs pris en compte, celui en cours compris.</summary>
    public const int PatchCount = 3;

    /// <summary>Un joueur est spécialiste d'un champion s'il est parmi ses plus joués, jusqu'à ce nombre.</summary>
    public const int SpecialtyCount = 3;

    /// <summary>Nombre de parties qui suffit pour un matchup : au-delà, les appels servent mieux aux autres recherches.</summary>
    public const int EnoughGames = 100;

    /// <summary>Serveurs où chercher les meilleurs joueurs.</summary>
    public static readonly IReadOnlyList<string> Regions = new List<string> { "EUW", "KR" };

    /// <summary>Durée qui couvre largement les patchs pris en compte : deux à trois semaines chacun, plus la pause de fin d'année.</summary>
    public static readonly TimeSpan MatchPeriod = TimeSpan.FromDays(63);
}
