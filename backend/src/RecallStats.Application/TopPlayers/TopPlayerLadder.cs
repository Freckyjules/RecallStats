using RecallStats.Application.Dtos;

namespace RecallStats.Application.TopPlayers;

/// <summary>Classement d'un serveur en cours de lecture : il demande plus d'appels que Riot n'en accepte d'un coup.</summary>
public class TopPlayerLadder
{
    private readonly Dictionary<string, RiotTopPlayerDto> _players;
    private int _nextPage;

    /// <summary>Joueurs lus jusque-là, chacun une seule fois.</summary>
    public IReadOnlyCollection<RiotTopPlayerDto> Players => _players.Values;

    /// <summary>Prochaine page de Diamant I à lire.</summary>
    public int NextPage
    {
        get { return _nextPage; }
    }

    /// <summary>Initialise un classement avec les joueurs Master et plus.</summary>
    /// <param name="players">Les joueurs.</param>
    public TopPlayerLadder(IReadOnlyList<RiotTopPlayerDto> players)
    {
        _players = new Dictionary<string, RiotTopPlayerDto>();
        _nextPage = 1;
        Add(players);
    }

    /// <summary>Ajoute une page de joueurs Diamant I.</summary>
    /// <param name="players">Les joueurs de la page.</param>
    public void AddPage(IReadOnlyList<RiotTopPlayerDto> players)
    {
        _nextPage++;
        Add(players);
    }

    private void Add(IReadOnlyList<RiotTopPlayerDto> players)
    {
        foreach (RiotTopPlayerDto player in players)
        {
            // Un joueur qui change de place entre deux appels apparaît deux fois : on garde son meilleur rang, lu en premier.
            _players.TryAdd(player.Puuid, player);
        }
    }
}
