namespace RecallStats.Application.Interfaces;

/// <summary>Cas d'usage du relevé automatique du rang.</summary>
public interface IRankSurveyService
{
    /// <summary>Relève le rang de tous les joueurs suivis, l'un après l'autre ; un joueur en erreur n'arrête pas les autres.</summary>
    /// <param name="ct">Jeton d'annulation.</param>
    /// <returns>Le nombre de joueurs relevés avec succès.</returns>
    Task<int> SurveyAllAsync(CancellationToken ct);
}
