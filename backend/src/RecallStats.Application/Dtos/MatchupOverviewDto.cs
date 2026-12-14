namespace RecallStats.Application.Dtos;

/// <summary>Vue d'ensemble des matchups du joueur, pour préparer une partie.</summary>
public class MatchupOverviewDto
{
    private List<MatchupSummaryDto> _mostPlayed;
    private bool _hasMore;
    private List<MatchupSummaryDto> _difficult;
    private List<MatchupSummaryDto> _strengths;

    /// <summary>Matchups les plus joués, du plus joué au moins joué.</summary>
    public List<MatchupSummaryDto> MostPlayed
    {
        get { return _mostPlayed; }
        set { _mostPlayed = value; }
    }

    /// <summary>Indique que d'autres matchups ont été joués.</summary>
    public bool HasMore
    {
        get { return _hasMore; }
        set { _hasMore = value; }
    }

    /// <summary>Matchups perdus plus souvent que gagnés, les pires d'abord.</summary>
    public List<MatchupSummaryDto> Difficult
    {
        get { return _difficult; }
        set { _difficult = value; }
    }

    /// <summary>Matchups gagnés plus souvent que perdus, les meilleurs d'abord.</summary>
    public List<MatchupSummaryDto> Strengths
    {
        get { return _strengths; }
        set { _strengths = value; }
    }

    /// <summary>Initialise une vue vide.</summary>
    public MatchupOverviewDto()
    {
        _mostPlayed = new List<MatchupSummaryDto>();
        _hasMore = false;
        _difficult = new List<MatchupSummaryDto>();
        _strengths = new List<MatchupSummaryDto>();
    }
}
