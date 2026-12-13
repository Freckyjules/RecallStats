using RecallStats.Domain.Entities;

namespace RecallStats.Domain.Repositories;

/// <summary>Stockage des meilleurs joueurs et de leurs champions de prédilection.</summary>
public interface ITopPlayerRepository
{
    /// <summary>Dernière lecture du classement d'un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le moment, ou <c>null</c> si le classement n'a jamais été lu.</returns>
    Task<DateTimeOffset?> GetLastListedAtAsync(string region, CancellationToken ct);

    /// <summary>Remplace le classement d'un serveur ; les joueurs toujours présents gardent leurs champions connus.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="players">Les joueurs du classement.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Une tâche terminée quand le classement est enregistré.</returns>
    Task ReplaceAsync(string region, IReadOnlyList<TopPlayer> players, CancellationToken ct);

    /// <summary>Joueurs dont les champions sont à lire : d'abord les inconnus, les mieux classés en premier, puis les plus anciennement lus.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="surveyedBefore">Moment avant lequel une lecture est trop vieille.</param>
    /// <param name="count">Nombre de joueurs au plus.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs à lire.</returns>
    Task<IReadOnlyList<TopPlayer>> GetToSurveyAsync(string region, DateTimeOffset surveyedBefore, int count, CancellationToken ct);

    /// <summary>Enregistre les champions lus.</summary>
    /// <param name="players">Les joueurs modifiés.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Une tâche terminée quand les joueurs sont enregistrés.</returns>
    Task UpdateAsync(IReadOnlyList<TopPlayer> players, CancellationToken ct);

    /// <summary>Spécialistes d'un champion sur un serveur.</summary>
    /// <param name="region">Le serveur.</param>
    /// <param name="championKey">Numéro Riot du champion.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Les joueurs, ceux dont c'est le champion le plus joué en premier, puis par LP.</returns>
    Task<IReadOnlyList<TopPlayer>> GetSpecialistsAsync(string region, int championKey, CancellationToken ct);

    /// <summary>Compte les joueurs connus, tous serveurs confondus.</summary>
    /// <param name="neverSurveyedOnly">Ne compter que ceux dont les champions n'ont jamais été lus.</param>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le nombre de joueurs.</returns>
    Task<int> CountAsync(bool neverSurveyedOnly, CancellationToken ct);
}
