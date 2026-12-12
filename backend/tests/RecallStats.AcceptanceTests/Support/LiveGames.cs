using RecallStats.Application.Dtos;
using RecallStats.Domain.Enums;

namespace RecallStats.AcceptanceTests.Support;

/// <summary>Fabrique les parties annoncées par le faux client de jeu.</summary>
public static class LiveGames
{
    /// <summary>Équipe du joueur de la machine.</summary>
    public const string MyTeam = "ORDER";

    /// <summary>Équipe ennemie.</summary>
    public const string EnemyTeam = "CHAOS";

    /// <summary>Partie qui vient de commencer.</summary>
    /// <param name="riotId">Le joueur de la machine.</param>
    /// <param name="mode">Le mode écrit dans le scénario.</param>
    /// <param name="champion">Le champion joué.</param>
    /// <param name="role">Le rôle, si le scénario le donne.</param>
    /// <returns>La partie, avec le joueur de la machine en premier.</returns>
    public static LiveClientGameDto Start(string riotId, string mode, string champion, LaneRole? role = null)
    {
        LiveClientGameDto game = new LiveClientGameDto { GameMode = Mode(mode), ActiveRiotId = riotId, GameTimeSeconds = 1 };
        game.Players.Add(new LiveClientPlayerDto { RiotId = riotId, ChampionId = champion, Team = MyTeam, Role = role });
        return game;
    }

    // En jeu, les files classées et normales ont toutes le même mode.
    private static string Mode(string label)
    {
        return label switch
        {
            "ARAM" => "ARAM",
            "Arena" => "CHERRY",
            _ => "CLASSIC"
        };
    }
}
