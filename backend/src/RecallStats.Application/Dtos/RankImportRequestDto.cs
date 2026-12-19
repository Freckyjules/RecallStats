using System.ComponentModel.DataAnnotations;

namespace RecallStats.Application.Dtos;

/// <summary>Historique de rang à importer pour le joueur affiché.</summary>
public class RankImportRequestDto
{
    private List<ImportedRankDto> _points;

    /// <summary>Les rangs lus, dans n'importe quel ordre.</summary>
    [Required]
    [MaxLength(20000)]
    public List<ImportedRankDto> Points
    {
        get { return _points; }
        set { _points = value; }
    }

    /// <summary>Initialise une demande vide, pour la désérialisation.</summary>
    public RankImportRequestDto()
    {
        _points = new List<ImportedRankDto>();
    }
}
