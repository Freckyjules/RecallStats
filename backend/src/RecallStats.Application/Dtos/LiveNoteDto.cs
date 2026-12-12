namespace RecallStats.Application.Dtos;

/// <summary>Note affichée pendant la partie, en lecture seule : sans identifiant, elle ne peut être ni modifiée ni supprimée depuis cet écran.</summary>
public class LiveNoteDto
{
    private string _heading;
    private bool? _win;
    private string _text;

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

    /// <summary>Initialise une note vide.</summary>
    public LiveNoteDto()
    {
        _heading = string.Empty;
        _win = null;
        _text = string.Empty;
    }
}
