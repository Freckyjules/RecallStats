using System.ComponentModel.DataAnnotations;

namespace RecallStats.Application.Dtos;

/// <summary>Demande de la vue d'ensemble des matchups.</summary>
public class MatchupOverviewQueryDto
{
    private int _count;

    /// <summary>Nombre de matchups les plus joués à renvoyer.</summary>
    [Range(1, 1000, ErrorMessage = "Le nombre de matchups doit être compris entre 1 et 1000")]
    public int Count
    {
        get { return _count; }
        set { _count = value; }
    }

    /// <summary>Initialise une demande des dix premiers.</summary>
    public MatchupOverviewQueryDto()
    {
        _count = 10;
    }
}
