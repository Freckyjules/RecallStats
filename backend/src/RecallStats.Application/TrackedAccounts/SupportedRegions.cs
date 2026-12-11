using RecallStats.Application.Dtos;

namespace RecallStats.Application.TrackedAccounts;

/// <summary>Serveurs League of Legends sur lesquels un compte peut être suivi.</summary>
public static class SupportedRegions
{
    /// <summary>Serveur présélectionné quand aucun compte n'est suivi.</summary>
    public const string DefaultCode = "EUW";

    private static readonly IReadOnlyList<RegionDto> _all = new List<RegionDto>
    {
        new RegionDto("EUW", "Europe Ouest", true),
        new RegionDto("EUNE", "Europe Nord et Est", false),
        new RegionDto("NA", "Amérique du Nord", false),
        new RegionDto("KR", "Corée", false),
        new RegionDto("JP", "Japon", false),
        new RegionDto("BR", "Brésil", false),
        new RegionDto("LAN", "Amérique latine Nord", false),
        new RegionDto("LAS", "Amérique latine Sud", false),
        new RegionDto("OCE", "Océanie", false),
        new RegionDto("TR", "Turquie", false),
        new RegionDto("ME", "Moyen-Orient", false),
        new RegionDto("SEA", "Asie du Sud-Est", false),
        new RegionDto("TW", "Taïwan", false),
        new RegionDto("VN", "Viêt Nam", false)
    };

    /// <summary>Tous les serveurs proposés, le serveur par défaut en premier.</summary>
    public static IReadOnlyList<RegionDto> All
    {
        get { return _all; }
    }

    /// <summary>Retrouve le code officiel d'un serveur, sans tenir compte de la casse.</summary>
    /// <param name="code">Le code saisi (ex. <c>euw</c>).</param>
    /// <returns>Le code officiel (ex. <c>EUW</c>), ou <c>null</c> si le serveur n'est pas proposé.</returns>
    public static string? Normalize(string code)
    {
        RegionDto? region = _all.FirstOrDefault(r => string.Equals(r.Code, code.Trim(), StringComparison.OrdinalIgnoreCase));
        return region?.Code;
    }
}
