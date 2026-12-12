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

    /// <summary>Complète l'équipe ennemie : cinq champions, un par rôle.</summary>
    /// <param name="game">La partie.</param>
    public static void AddEnemies(LiveClientGameDto game)
    {
        (string Champion, LaneRole Role)[] enemies =
        {
            ("Garen", LaneRole.Top), ("LeeSin", LaneRole.Jungle), ("Zed", LaneRole.Mid), ("Caitlyn", LaneRole.Adc), ("Leona", LaneRole.Support)
        };
        foreach ((string champion, LaneRole role) in enemies)
        {
            game.Players.Add(new LiveClientPlayerDto { RiotId = $"Ennemi{role}#EUW", ChampionId = champion, Team = EnemyTeam, Role = role });
        }
    }

    /// <summary>Place un champion ennemi à un rôle.</summary>
    /// <param name="game">La partie.</param>
    /// <param name="champion">Le champion.</param>
    /// <param name="role">Le rôle.</param>
    /// <param name="riotId">Le compte qui le joue, si le scénario le donne.</param>
    public static void SetEnemy(LiveClientGameDto game, string champion, LaneRole role, string? riotId = null)
    {
        LiveClientPlayerDto enemy = game.Players.Single(p => p.Team == EnemyTeam && p.Role == role);
        enemy.ChampionId = champion;
        enemy.RiotId = riotId ?? enemy.RiotId;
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
