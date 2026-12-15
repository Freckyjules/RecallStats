namespace RecallStats.Domain.Entities;

/// <summary>Partie déjà lue pour « Master + » : elle n'est jamais redemandée à Riot, même si un autre joueur l'a jouée.</summary>
public class SweptMatch
{
    private int _id;
    private string _matchId;
    private string _region;
    private string _patch;

    /// <summary>Identifiant technique attribué par la base.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Identifiant Riot de la partie.</summary>
    public string MatchId
    {
        get { return _matchId; }
        set { _matchId = value; }
    }

    /// <summary>Code du serveur de la partie (ex. <c>KR</c>).</summary>
    public string Region
    {
        get { return _region; }
        set { _region = value; }
    }

    /// <summary>Patch de la partie (ex. <c>16.24</c>), pour l'oublier avec les autres parties de ce patch.</summary>
    public string Patch
    {
        get { return _patch; }
        set { _patch = value; }
    }

    /// <summary>Initialise une partie vide.</summary>
    public SweptMatch()
    {
        _id = 0;
        _matchId = string.Empty;
        _region = string.Empty;
        _patch = string.Empty;
    }
}
