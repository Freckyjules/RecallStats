namespace RecallStats.Infrastructure.Riot;

/// <summary>Événement d'une chronologie ; seuls les champs des objets et des kills sont lus.</summary>
public class RiotTimelineEventResponse
{
    private string _type;
    private long _timestamp;
    private int _participantId;
    private int _itemId;
    private int _beforeId;
    private int _killerId;
    private int _victimId;
    private List<int>? _assistingParticipantIds;

    /// <summary>Nature de l'événement (ex. <c>ITEM_PURCHASED</c>, <c>CHAMPION_KILL</c>).</summary>
    public string Type
    {
        get { return _type; }
        set { _type = value; }
    }

    /// <summary>Moment de l'événement, en millisecondes de partie.</summary>
    public long Timestamp
    {
        get { return _timestamp; }
        set { _timestamp = value; }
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

    /// <summary>Tueur d'un kill ; 0 pour une tourelle ou un monstre.</summary>
    public int KillerId
    {
        get { return _killerId; }
        set { _killerId = value; }
    }

    /// <summary>Victime d'un kill.</summary>
    public int VictimId
    {
        get { return _victimId; }
        set { _victimId = value; }
    }

    /// <summary>Joueurs qui ont aidé au kill ; absent quand personne n'a aidé.</summary>
    public List<int>? AssistingParticipantIds
    {
        get { return _assistingParticipantIds; }
        set { _assistingParticipantIds = value; }
    }

    /// <summary>Initialise un événement vide, pour la désérialisation.</summary>
    public RiotTimelineEventResponse()
    {
        _type = string.Empty;
        _timestamp = 0;
        _participantId = 0;
        _itemId = 0;
        _beforeId = 0;
        _killerId = 0;
        _victimId = 0;
        _assistingParticipantIds = null;
    }
}
