namespace RecallStats.Application.Dtos;

/// <summary>Avancement de la lecture des parties de la saison.</summary>
public class MatchSyncDto
{
    private int _total;
    private int _pending;

    /// <summary>Nombre de parties de la saison, tous types pris en charge confondus.</summary>
    public int Total
    {
        get { return _total; }
        set { _total = value; }
    }

    /// <summary>Nombre de parties encore à lire chez Riot ; 0 quand tout est à jour.</summary>
    public int Pending
    {
        get { return _pending; }
        set { _pending = value; }
    }

    /// <summary>Initialise un avancement vide.</summary>
    public MatchSyncDto()
    {
        _total = 0;
        _pending = 0;
    }
}
