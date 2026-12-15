using RecallStats.Application.Interfaces;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Faux catalogue d'icônes de profil : une adresse qui porte le numéro de l'icône, sans appeler Data Dragon.</summary>
public class FakeProfileIconCatalog : IProfileIconCatalog
{
    /// <summary>Adresse donnée à une icône de profil.</summary>
    /// <param name="profileIconId">Numéro de l'icône.</param>
    /// <returns>L'adresse.</returns>
    public static string UrlOf(int profileIconId) => $"https://images.test/profileicon/{profileIconId}.png";

    /// <inheritdoc />
    public Task<string> GetUrlAsync(int profileIconId, CancellationToken ct) => Task.FromResult(UrlOf(profileIconId));
}
