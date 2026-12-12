using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Partie d'un scénario dont on décrit les achats avant de la donner au faux Riot.</summary>
public class ItemGame
{
    private readonly string _champion;
    private readonly string _opponent;
    private readonly LaneRole _role;
    private readonly MatchQueue _queue;
    private readonly List<RiotItemEventDto> _events;
    private bool _win;

    /// <summary>Champion joué.</summary>
    public string Champion
    {
        get { return _champion; }
    }

    /// <summary>Champion adverse.</summary>
    public string Opponent
    {
        get { return _opponent; }
    }

    /// <summary>Rôle joué.</summary>
    public LaneRole Role
    {
        get { return _role; }
    }

    /// <summary>File jouée.</summary>
    public MatchQueue Queue
    {
        get { return _queue; }
    }

    /// <summary>Résultat.</summary>
    public bool Win
    {
        get { return _win; }
        set { _win = value; }
    }

    /// <summary>Achats et annulations, dans l'ordre.</summary>
    public List<RiotItemEventDto> Events
    {
        get { return _events; }
    }

    /// <summary>Initialise une partie sans achat.</summary>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="opponent">Le champion adverse.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="queue">La file.</param>
    /// <param name="win">Le résultat.</param>
    public ItemGame(string champion, string opponent, LaneRole role, MatchQueue queue, bool win)
    {
        _champion = champion;
        _opponent = opponent;
        _role = role;
        _queue = queue;
        _events = new List<RiotItemEventDto>();
        _win = win;
    }

    /// <summary>Achète des objets, dans l'ordre.</summary>
    /// <param name="names">Les noms français.</param>
    public void Buy(params string[] names) => _events.AddRange(names.Select(n => new RiotItemEventDto { ItemId = FakeItemCatalog.IdOf(n) }));

    /// <summary>Annule l'achat d'un objet.</summary>
    /// <param name="name">Le nom français.</param>
    public void Undo(string name) => _events.Add(new RiotItemEventDto { ItemId = FakeItemCatalog.IdOf(name), IsUndo = true });
}
