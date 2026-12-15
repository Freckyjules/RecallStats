using RecallStats.Domain.Entities;

namespace RecallStats.Application.TopPlayers;

/// <summary>Lecture en cours des parties des joueurs Master et plus d'un serveur : un joueur à la fois, une partie à la fois.</summary>
public class MasterSweep
{
    private readonly Queue<string> _pending;
    private HashSet<string> _masters;
    private DateTimeOffset _mastersReadAt;
    private TopPlayer? _player;

    /// <summary>Joueur dont les parties sont en cours de lecture ; <c>null</c> entre deux joueurs.</summary>
    public TopPlayer? Player
    {
        get { return _player; }
    }

    /// <summary>Indique qu'il reste des parties du joueur à lire.</summary>
    public bool HasPending => _pending.Count > 0;

    /// <summary>Prochaine partie à lire ; elle reste dans la liste tant que <see cref="Skip"/> n'est pas appelé.</summary>
    public string Next => _pending.Peek();

    /// <summary>Initialise une lecture vide, sans joueur Master connu.</summary>
    public MasterSweep()
    {
        _pending = new Queue<string>();
        _masters = new HashSet<string>();
        _mastersReadAt = DateTimeOffset.MinValue;
        _player = null;
    }

    /// <summary>Indique qu'aucun joueur Master et plus n'est connu, comme avant la première lecture du classement.</summary>
    public bool KnowsNoMaster => _masters.Count == 0;

    /// <summary>Indique si la liste des joueurs Master et plus est à relire : trop vieille, ou encore vide.</summary>
    /// <param name="now">L'heure actuelle.</param>
    /// <param name="lifetime">Durée pendant laquelle une liste reste bonne.</param>
    /// <returns><c>true</c> s'il faut la relire.</returns>
    public bool MustReadMasters(DateTimeOffset now, TimeSpan lifetime) => KnowsNoMaster || now - _mastersReadAt >= lifetime;

    /// <summary>Garde la liste des joueurs Master et plus du serveur.</summary>
    /// <param name="puuids">Leurs identifiants Riot.</param>
    /// <param name="now">L'heure de la lecture.</param>
    public void SetMasters(IEnumerable<string> puuids, DateTimeOffset now)
    {
        _masters = puuids.ToHashSet();
        _mastersReadAt = now;
    }

    /// <summary>Indique si un joueur est Master et plus sur ce serveur.</summary>
    /// <param name="puuid">Identifiant Riot du joueur.</param>
    /// <returns><c>true</c> s'il l'est.</returns>
    public bool IsMaster(string puuid) => _masters.Contains(puuid);

    /// <summary>Commence la lecture des parties d'un joueur.</summary>
    /// <param name="player">Le joueur.</param>
    /// <param name="matchIds">Ses parties pas encore lues, de la plus récente à la plus ancienne.</param>
    public void Start(TopPlayer player, IEnumerable<string> matchIds)
    {
        _player = player;
        _pending.Clear();
        foreach (string matchId in matchIds)
        {
            _pending.Enqueue(matchId);
        }
    }

    /// <summary>Retire la prochaine partie, qui vient d'être lue.</summary>
    public void Skip() => _pending.Dequeue();

    /// <summary>Oublie les parties restantes : elles sont plus anciennes que la dernière lue, déjà trop vieille.</summary>
    public void Close() => _pending.Clear();

    /// <summary>Passe au joueur suivant.</summary>
    public void Finish()
    {
        _player = null;
        _pending.Clear();
    }
}
