namespace RecallStats.Infrastructure.Riot;

/// <summary>Correspondance entre un code de serveur et les hôtes de l'API Riot à interroger.</summary>
public static class RiotRouting
{
    private static readonly IReadOnlyDictionary<string, string> _platforms = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "EUW", "euw1" },
        { "EUNE", "eun1" },
        { "NA", "na1" },
        { "KR", "kr" },
        { "JP", "jp1" },
        { "BR", "br1" },
        { "LAN", "la1" },
        { "LAS", "la2" },
        { "OCE", "oc1" },
        { "TR", "tr1" },
        { "ME", "me1" },
        { "SEA", "sg2" },
        { "TW", "tw2" },
        { "VN", "vn2" }
    };

    private static readonly IReadOnlyDictionary<string, string> _accountClusters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "EUW", "europe" },
        { "EUNE", "europe" },
        { "TR", "europe" },
        { "ME", "europe" },
        { "NA", "americas" },
        { "BR", "americas" },
        { "LAN", "americas" },
        { "LAS", "americas" },
        { "KR", "asia" },
        { "JP", "asia" },
        { "OCE", "asia" },
        { "SEA", "asia" },
        { "TW", "asia" },
        { "VN", "asia" }
    };

    private static readonly IReadOnlyDictionary<string, string> _matchClusters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "EUW", "europe" },
        { "EUNE", "europe" },
        { "TR", "europe" },
        { "ME", "europe" },
        { "NA", "americas" },
        { "BR", "americas" },
        { "LAN", "americas" },
        { "LAS", "americas" },
        { "KR", "asia" },
        { "JP", "asia" },
        { "OCE", "sea" },
        { "SEA", "sea" },
        { "TW", "sea" },
        { "VN", "sea" }
    };

    /// <summary>Hôte de la plateforme du serveur, pour les API propres à League of Legends.</summary>
    /// <param name="region">Code du serveur (ex. <c>EUW</c>).</param>
    /// <returns>L'URL de base, ex. <c>https://euw1.api.riotgames.com</c>.</returns>
    /// <exception cref="ArgumentException">Le serveur n'est pas connu.</exception>
    public static Uri PlatformHost(string region) => BuildHost(_platforms, region);

    /// <summary>Hôte du cluster régional le plus proche, pour l'API des comptes Riot.</summary>
    /// <param name="region">Code du serveur (ex. <c>EUW</c>).</param>
    /// <returns>L'URL de base, ex. <c>https://europe.api.riotgames.com</c>.</returns>
    /// <exception cref="ArgumentException">Le serveur n'est pas connu.</exception>
    public static Uri AccountHost(string region) => BuildHost(_accountClusters, region);

    /// <summary>Hôte du cluster régional qui conserve les parties du serveur, pour Match-v5.</summary>
    /// <param name="region">Code du serveur (ex. <c>EUW</c>).</param>
    /// <returns>L'URL de base, ex. <c>https://europe.api.riotgames.com</c>.</returns>
    /// <exception cref="ArgumentException">Le serveur n'est pas connu.</exception>
    public static Uri MatchHost(string region) => BuildHost(_matchClusters, region);

    private static Uri BuildHost(IReadOnlyDictionary<string, string> hosts, string region)
    {
        if (!hosts.TryGetValue(region, out string? host))
        {
            throw new ArgumentException($"Serveur inconnu : {region}.", nameof(region));
        }

        return new Uri($"https://{host}.api.riotgames.com");
    }
}
