using RecallStats.Application.Debriefs;
using RecallStats.Application.Dtos;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Lit et écrit la note d'un critère par sa clé, comme le fait l'écran.</summary>
public static class RatingKeys
{
    /// <summary>Lit la note d'un critère.</summary>
    /// <param name="ratings">Les notes.</param>
    /// <param name="key">La clé du critère.</param>
    /// <returns>La note, ou <c>null</c> si le critère n'est pas noté.</returns>
    public static int? Get(DebriefRatingsDto ratings, string key)
    {
        return key switch
        {
            DebriefCriteria.EarlyLane => ratings.EarlyLane,
            DebriefCriteria.PreSix => ratings.PreSix,
            DebriefCriteria.PostSix => ratings.PostSix,
            DebriefCriteria.WaveManagement => ratings.WaveManagement,
            DebriefCriteria.AllIn => ratings.AllIn,
            DebriefCriteria.Teamfights => ratings.Teamfights,
            DebriefCriteria.Scaling => ratings.Scaling,
            DebriefCriteria.Enjoyment => ratings.Enjoyment,
            _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Critère inconnu.")
        };
    }

    /// <summary>Écrit la note d'un critère.</summary>
    /// <param name="ratings">Les notes.</param>
    /// <param name="key">La clé du critère.</param>
    /// <param name="rating">La note, ou <c>null</c> pour l'effacer.</param>
    public static void Set(DebriefRatingsDto ratings, string key, int? rating)
    {
        switch (key)
        {
            case DebriefCriteria.EarlyLane:
                ratings.EarlyLane = rating;
                break;
            case DebriefCriteria.PreSix:
                ratings.PreSix = rating;
                break;
            case DebriefCriteria.PostSix:
                ratings.PostSix = rating;
                break;
            case DebriefCriteria.WaveManagement:
                ratings.WaveManagement = rating;
                break;
            case DebriefCriteria.AllIn:
                ratings.AllIn = rating;
                break;
            case DebriefCriteria.Teamfights:
                ratings.Teamfights = rating;
                break;
            case DebriefCriteria.Scaling:
                ratings.Scaling = rating;
                break;
            case DebriefCriteria.Enjoyment:
                ratings.Enjoyment = rating;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(key), key, "Critère inconnu.");
        }
    }
}
