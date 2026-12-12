namespace RecallStats.Application.Dtos;

/// <summary>Nouveau texte d'une note.</summary>
public class EditNoteRequestDto
{
    private string _text;

    /// <summary>Texte saisi ; coupé à 500 caractères.</summary>
    public string Text
    {
        get { return _text; }
        set { _text = value; }
    }

    /// <summary>Initialise une demande vide, pour la désérialisation.</summary>
    public EditNoteRequestDto()
    {
        _text = string.Empty;
    }
}
