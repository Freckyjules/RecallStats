using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Statistiques d'une file classée, prêtes à afficher.</summary>
public class QueueStatsDto
{
    private RankedQueue _queue;
    private string _queueLabel;
    private bool _isRanked;
    private string _tier;
    private string _rankLabel;
    private int _leaguePoints;
    private int _wins;
    private int _losses;
    private double _winRate;

    /// <summary>File concernée.</summary>
    public RankedQueue Queue
    {
        get { return _queue; }
        set { _queue = value; }
    }

    /// <summary>Libellé de la file (ex. « Solo/Duo »).</summary>
    public string QueueLabel
    {
        get { return _queueLabel; }
        set { _queueLabel = value; }
    }

    /// <summary>Indique un classement dans cette file.</summary>
    public bool IsRanked
    {
        get { return _isRanked; }
        set { _isRanked = value; }
    }

    /// <summary>Palier au format Riot (ex. <c>GOLD</c>), pour l'emblème ; vide si non classé.</summary>
    public string Tier
    {
        get { return _tier; }
        set { _tier = value; }
    }

    /// <summary>Rang du moment sans les LP (ex. « Or II », « Master »), ou « Non classé ».</summary>
    public string RankLabel
    {
        get { return _rankLabel; }
        set { _rankLabel = value; }
    }

    /// <summary>LP du moment.</summary>
    public int LeaguePoints
    {
        get { return _leaguePoints; }
        set { _leaguePoints = value; }
    }

    /// <summary>Victoires sur la période choisie.</summary>
    public int Wins
    {
        get { return _wins; }
        set { _wins = value; }
    }

    /// <summary>Défaites sur la période choisie.</summary>
    public int Losses
    {
        get { return _losses; }
        set { _losses = value; }
    }

    /// <summary>Nombre de parties sur la période choisie ; 0 signifie « Aucune partie sur cette période ».</summary>
    public int Games => _wins + _losses;

    /// <summary>Pourcentage de victoires sur la période, arrondi à un chiffre après la virgule (ex. 66.7).</summary>
    public double WinRate
    {
        get { return _winRate; }
        set { _winRate = value; }
    }

    /// <summary>Initialise une file vide, non classée.</summary>
    public QueueStatsDto()
    {
        _queue = RankedQueue.SoloDuo;
        _queueLabel = string.Empty;
        _isRanked = false;
        _tier = string.Empty;
        _rankLabel = string.Empty;
        _leaguePoints = 0;
        _wins = 0;
        _losses = 0;
        _winRate = 0;
    }
}
