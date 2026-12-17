namespace RecallStats.Application.Dtos;

/// <summary>Note telle qu'affichée.</summary>
public class MatchupNoteDto
{
    private int _id;
    private string _heading;
    private bool? _win;
    private string? _score;
    private int? _enjoyment;
    private string _text;

    /// <summary>Identifiant, pour modifier ou supprimer la note.</summary>
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    /// <summary>Entête affiché (ex. « 11/12/2026 · Défaite »).</summary>
    public string Heading
    {
        get { return _heading; }
        set { _heading = value; }
    }

    /// <summary>Résultat de la partie notée, pour la couleur de la pastille.</summary>
    public bool? Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Texte de la note.</summary>
    public string Text
    {
        get { return _text; }
        set { _text = value; }
    }

    /// <summary>Score « tués / morts / assistances » de la partie notée ; <c>null</c> pour une note libre ou sans détail.</summary>
    public string? Score
    {
        get { return _score; }
        set { _score = value; }
    }

    /// <summary>Plaisir de jeu noté au débrief de la partie, de 0 à 5 ; <c>null</c> s'il n'est pas noté.</summary>
    public int? Enjoyment
    {
        get { return _enjoyment; }
        set { _enjoyment = value; }
    }

    /// <summary>Initialise une note vide.</summary>
    public MatchupNoteDto()
    {
        _id = 0;
        _heading = string.Empty;
        _win = null;
        _score = null;
        _enjoyment = null;
        _text = string.Empty;
    }
}
