namespace RecallStats.Application.Dtos;

/// <summary>Profil d'invocateur d'un joueur sur un serveur, tel que Riot le décrit.</summary>
public class RiotSummonerDto
{
    private int _profileIconId;
    private int _summonerLevel;

    /// <summary>Numéro de l'icône de profil choisie dans le jeu.</summary>
    public int ProfileIconId
    {
        get { return _profileIconId; }
        set { _profileIconId = value; }
    }

    /// <summary>Niveau du compte sur ce serveur.</summary>
    public int SummonerLevel
    {
        get { return _summonerLevel; }
        set { _summonerLevel = value; }
    }

    /// <summary>Initialise un profil vide.</summary>
    public RiotSummonerDto()
    {
        _profileIconId = 0;
        _summonerLevel = 0;
    }
}
