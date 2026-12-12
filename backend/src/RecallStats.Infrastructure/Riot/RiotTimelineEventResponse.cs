namespace RecallStats.Infrastructure.Riot;

/// <summary>Événement d'une chronologie ; seuls les champs des objets sont lus.</summary>
public class RiotTimelineEventResponse
{
    private string _type;
    private int _participantId;
    private int _itemId;
    private int _beforeId;

    /// <summary>Nature de l'événement (ex. <c>ITEM_PURCHASED</c>).</summary>
    public string Type
    {
        get { return _type; }
        set { _type = value; }
    }

    /// <summary>Numéro du joueur concerné.</summary>
    public int ParticipantId
    {
        get { return _participantId; }
        set { _participantId = value; }
    }

    /// <summary>Objet acheté.</summary>
    public int ItemId
    {
        get { return _itemId; }
        set { _itemId = value; }
    }

    /// <summary>Objet retiré par une annulation ; 0 quand c'est une vente qui est annulée.</summary>
    public int BeforeId
    {
        get { return _beforeId; }
        set { _beforeId = value; }
    }

    /// <summary>Initialise un événement vide, pour la désérialisation.</summary>
    public RiotTimelineEventResponse()
    {
        _type = string.Empty;
        _participantId = 0;
        _itemId = 0;
        _beforeId = 0;
    }
}
