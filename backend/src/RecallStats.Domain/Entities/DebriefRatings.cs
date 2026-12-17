namespace RecallStats.Domain.Entities;

/// <summary>Notes de 0 à 5 d'un débrief, une par critère ; un critère non noté vaut <c>null</c>.</summary>
public class DebriefRatings
{
    private int? _earlyLane;
    private int? _preSix;
    private int? _postSix;
    private int? _waveManagement;
    private int? _allIn;
    private int? _teamfights;
    private int? _scaling;
    private int? _enjoyment;

    /// <summary>Note du début de lane (niveaux 1 à 3), de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? EarlyLane
    {
        get { return _earlyLane; }
        set { _earlyLane = value; }
    }

    /// <summary>Note de la phase avant le niveau 6 (niveaux 3 à 5), de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? PreSix
    {
        get { return _preSix; }
        set { _preSix = value; }
    }

    /// <summary>Note de la phase après le niveau 6, de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? PostSix
    {
        get { return _postSix; }
        set { _postSix = value; }
    }

    /// <summary>Note de la gestion des vagues, de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? WaveManagement
    {
        get { return _waveManagement; }
        set { _waveManagement = value; }
    }

    /// <summary>Note des engagements en un contre un, de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? AllIn
    {
        get { return _allIn; }
        set { _allIn = value; }
    }

    /// <summary>Note des combats d'équipe, de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? Teamfights
    {
        get { return _teamfights; }
        set { _teamfights = value; }
    }

    /// <summary>Note du scaling, objets complets à 30 min et plus, de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? Scaling
    {
        get { return _scaling; }
        set { _scaling = value; }
    }

    /// <summary>Plaisir de jeu, de 0 à 5 ; <c>null</c> si non noté.</summary>
    public int? Enjoyment
    {
        get { return _enjoyment; }
        set { _enjoyment = value; }
    }

    /// <summary>Initialise des notes vides : aucun critère noté.</summary>
    public DebriefRatings()
    {
        _earlyLane = null;
        _preSix = null;
        _postSix = null;
        _waveManagement = null;
        _allIn = null;
        _teamfights = null;
        _scaling = null;
        _enjoyment = null;
    }
}
