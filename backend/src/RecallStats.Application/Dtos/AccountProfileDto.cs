namespace RecallStats.Application.Dtos;

/// <summary>Profil affiché sur la carte du compte suivi : icône, niveau, bandeau et historique gardé par l'application.</summary>
public class AccountProfileDto
{
    private string _profileIconUrl;
    private int? _summonerLevel;
    private ChampionDto? _bannerChampion;
    private DateTimeOffset _trackedSince;
    private int _gamesCount;
    private int _notesCount;

    /// <summary>Adresse de l'icône de profil ; vide si Riot n'a pas répondu.</summary>
    public string ProfileIconUrl
    {
        get { return _profileIconUrl; }
        set { _profileIconUrl = value; }
    }

    /// <summary>Niveau du compte ; <c>null</c> si Riot n'a pas répondu.</summary>
    public int? SummonerLevel
    {
        get { return _summonerLevel; }
        set { _summonerLevel = value; }
    }

    /// <summary>Champion le plus joué, dont l'image remplit le bandeau ; <c>null</c> tant qu'aucune partie n'est enregistrée.</summary>
    public ChampionDto? BannerChampion
    {
        get { return _bannerChampion; }
        set { _bannerChampion = value; }
    }

    /// <summary>Moment où le compte a été déclaré pour la première fois.</summary>
    public DateTimeOffset TrackedSince
    {
        get { return _trackedSince; }
        set { _trackedSince = value; }
    }

    /// <summary>Nombre de parties enregistrées, remakes exclus.</summary>
    public int GamesCount
    {
        get { return _gamesCount; }
        set { _gamesCount = value; }
    }

    /// <summary>Nombre de notes écrites sur des matchups.</summary>
    public int NotesCount
    {
        get { return _notesCount; }
        set { _notesCount = value; }
    }

    /// <summary>Initialise un profil vide, pour la désérialisation.</summary>
    public AccountProfileDto()
    {
        _profileIconUrl = string.Empty;
        _summonerLevel = null;
        _bannerChampion = null;
        _trackedSince = DateTimeOffset.MinValue;
        _gamesCount = 0;
        _notesCount = 0;
    }
}
