namespace RecallStats.Application.TopPlayers;

/// <summary>Parties d'un des meilleurs joueurs qui restent à lire, et ce que les précédentes ont donné.</summary>
public class TopPlayerMatchList
{
    // Avant toute lecture, un spécialiste a environ 15 % de chances d'avoir joué le champion dans une partie donnée (mesuré sur 545 parties).
    private const double PriorGames = 0.3;
    private const double PriorReads = 2;

    /// <summary>Chances qu'une partie d'un joueur dont on n'a encore rien lu soit avec le champion cherché.</summary>
    public const double UnknownChance = PriorGames / PriorReads;

    private readonly Queue<string> _pending;
    private readonly Dictionary<string, int> _gamesByChampion;
    private readonly DateTimeOffset _listedAt;
    private int _readCount;

    /// <summary>Moment où la liste a été demandée à Riot.</summary>
    public DateTimeOffset ListedAt
    {
        get { return _listedAt; }
    }

    /// <summary>Indique qu'il reste des parties à lire.</summary>
    public bool HasPending => _pending.Count > 0;

    /// <summary>Prochaine partie à lire ; elle reste dans la liste tant que <see cref="Skip"/> n'est pas appelé.</summary>
    public string Next => _pending.Peek();

    /// <summary>Initialise la liste d'un joueur.</summary>
    /// <param name="pending">Les parties à lire, de la plus récente à la plus ancienne.</param>
    /// <param name="readChampions">Le champion de chaque partie déjà lue.</param>
    /// <param name="listedAt">Moment de la demande.</param>
    public TopPlayerMatchList(IEnumerable<string> pending, IReadOnlyCollection<string> readChampions, DateTimeOffset listedAt)
    {
        _pending = new Queue<string>(pending);
        _gamesByChampion = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        _listedAt = listedAt;
        _readCount = 0;
        foreach (string champion in readChampions)
        {
            AddRead(champion);
        }
    }

    /// <summary>Retire la prochaine partie, qui vient d'être lue ou que Riot ne connaît plus.</summary>
    public void Skip() => _pending.Dequeue();

    /// <summary>Note le champion d'une partie lue.</summary>
    /// <param name="championId">Le champion.</param>
    public void AddRead(string championId)
    {
        _readCount++;
        _gamesByChampion[championId] = _gamesByChampion.GetValueOrDefault(championId) + 1;
    }

    /// <summary>Oublie les parties restantes : elles sont plus anciennes que la dernière lue, déjà trop vieille.</summary>
    public void Close() => _pending.Clear();

    /// <summary>Chances que la prochaine partie soit avec un champion, d'après celles déjà lues.</summary>
    /// <param name="championId">Le champion cherché.</param>
    /// <returns>Une valeur entre 0 et 1 ; les joueurs les plus prometteurs sont lus en premier.</returns>
    public double ChanceOf(string championId) => (_gamesByChampion.GetValueOrDefault(championId) + PriorGames) / (_readCount + PriorReads);
}
