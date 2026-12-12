namespace RecallStats.Application.Dtos;

/// <summary>Achat d'objet dans la chronologie d'une partie, ou annulation de cet achat.</summary>
public class RiotItemEventDto
{
    private int _itemId;
    private bool _isUndo;

    /// <summary>Identifiant Riot de l'objet.</summary>
    public int ItemId
    {
        get { return _itemId; }
        set { _itemId = value; }
    }

    /// <summary>L'achat de cet objet est annulé.</summary>
    public bool IsUndo
    {
        get { return _isUndo; }
        set { _isUndo = value; }
    }

    /// <summary>Initialise un événement vide.</summary>
    public RiotItemEventDto()
    {
        _itemId = 0;
        _isUndo = false;
    }
}
