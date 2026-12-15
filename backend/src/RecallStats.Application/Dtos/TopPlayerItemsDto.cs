namespace RecallStats.Application.Dtos;

/// <summary>Objets des meilleurs joueurs sur un matchup, et avancement de la recherche de leurs parties.</summary>
public class TopPlayerItemsDto
{
    private MatchupItemsDto _items;
    private bool _isSearching;
    private bool _isPaused;
    private int _playersTotal;
    private int _playersPending;
    private int? _masterProgress;

    /// <summary>Objets calculés sur les parties trouvées.</summary>
    public MatchupItemsDto Items
    {
        get { return _items; }
        set { _items = value; }
    }

    /// <summary>Indique que des parties restent peut-être à trouver.</summary>
    public bool IsSearching
    {
        get { return _isSearching; }
        set { _isSearching = value; }
    }

    /// <summary>Indique que Riot ne répond plus : la recherche reprendra d'elle-même.</summary>
    public bool IsPaused
    {
        get { return _isPaused; }
        set { _isPaused = value; }
    }

    /// <summary>Nombre de joueurs Diamant I et plus connus.</summary>
    public int PlayersTotal
    {
        get { return _playersTotal; }
        set { _playersTotal = value; }
    }

    /// <summary>Nombre de ces joueurs dont les champions n'ont pas encore été lus.</summary>
    public int PlayersPending
    {
        get { return _playersPending; }
        set { _playersPending = value; }
    }

    /// <summary>Part des joueurs Master et plus dont les parties ont été lues au moins une fois, en pourcentage arrondi à l'inférieur ; <c>null</c> une fois toutes lues, ou pour les spécialistes.</summary>
    public int? MasterProgress
    {
        get { return _masterProgress; }
        set { _masterProgress = value; }
    }

    /// <summary>Initialise un résultat vide.</summary>
    public TopPlayerItemsDto()
    {
        _items = new MatchupItemsDto();
        _isSearching = false;
        _isPaused = false;
        _playersTotal = 0;
        _playersPending = 0;
        _masterProgress = null;
    }
}
