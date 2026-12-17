using RecallStats.Application.Dtos;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.Debriefs;

/// <summary>Échelle des notes d'un débrief : de 0 à 5, ou rien pour un critère non noté.</summary>
public static class DebriefRatingScale
{
    /// <summary>Note la plus haute.</summary>
    public const int Max = 5;

    /// <summary>Recopie les notes reçues de l'écran.</summary>
    /// <param name="dto">Les notes reçues.</param>
    /// <returns>Les notes à enregistrer.</returns>
    public static DebriefRatings ToEntity(DebriefRatingsDto dto)
    {
        return new DebriefRatings
        {
            EarlyLane = dto.EarlyLane,
            PreSix = dto.PreSix,
            PostSix = dto.PostSix,
            WaveManagement = dto.WaveManagement,
            AllIn = dto.AllIn,
            Teamfights = dto.Teamfights,
            Scaling = dto.Scaling,
            Enjoyment = dto.Enjoyment
        };
    }

    /// <summary>Recopie les notes enregistrées pour l'écran.</summary>
    /// <param name="ratings">Les notes enregistrées.</param>
    /// <returns>Les notes à afficher.</returns>
    public static DebriefRatingsDto ToDto(DebriefRatings ratings)
    {
        return new DebriefRatingsDto
        {
            EarlyLane = ratings.EarlyLane,
            PreSix = ratings.PreSix,
            PostSix = ratings.PostSix,
            WaveManagement = ratings.WaveManagement,
            AllIn = ratings.AllIn,
            Teamfights = ratings.Teamfights,
            Scaling = ratings.Scaling,
            Enjoyment = ratings.Enjoyment
        };
    }

    /// <summary>Indique si chaque note donnée est entre 0 et 5.</summary>
    /// <param name="ratings">Les notes.</param>
    /// <returns><c>true</c> si toutes les notes données sont dans l'échelle.</returns>
    public static bool IsValid(DebriefRatings ratings) => All(ratings).All(r => r is null || (r >= 0 && r <= Max));

    /// <summary>Indique si au moins un critère est noté.</summary>
    /// <param name="ratings">Les notes.</param>
    /// <returns><c>true</c> si un critère au moins a une note, même 0.</returns>
    public static bool HasAny(DebriefRatings ratings) => All(ratings).Any(r => r is not null);

    /// <summary>Les notes dans l'ordre des critères à l'écran.</summary>
    /// <param name="ratings">Les notes.</param>
    /// <returns>Les huit notes, <c>null</c> pour un critère non noté.</returns>
    public static IReadOnlyList<int?> All(DebriefRatings ratings)
    {
        return new List<int?>
        {
            ratings.EarlyLane,
            ratings.PreSix,
            ratings.PostSix,
            ratings.WaveManagement,
            ratings.AllIn,
            ratings.Teamfights,
            ratings.Scaling,
            ratings.Enjoyment
        };
    }
}
