using RecallStats.Domain.Enums;

namespace RecallStats.Application.Dtos;

/// <summary>Joueur d'une partie ouverte dans le jeu.</summary>
public class LiveClientPlayerDto
{
    private string _riotId;
    private string _championId;
    private string _team;
    private LaneRole? _role;

    /// <summary>Riot ID du joueur ; ne sert qu'à reconnaître le compte suivi, jamais renvoyé à l'écran pour un adversaire.</summary>
    public string RiotId
    {
        get { return _riotId; }
        set { _riotId = value; }
    }

    /// <summary>Identifiant Riot du champion.</summary>
    public string ChampionId
    {
        get { return _championId; }
        set { _championId = value; }
    }

    /// <summary>Équipe (<c>ORDER</c> ou <c>CHAOS</c>).</summary>
    public string Team
    {
        get { return _team; }
        set { _team = value; }
    }

    /// <summary>Rôle annoncé ; <c>null</c> si le client ne le donne pas.</summary>
    public LaneRole? Role
    {
        get { return _role; }
        set { _role = value; }
    }

    /// <summary>Initialise un joueur vide.</summary>
    public LiveClientPlayerDto()
    {
        _riotId = string.Empty;
        _championId = string.Empty;
        _team = string.Empty;
        _role = null;
    }
}
