using Microsoft.EntityFrameworkCore;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data;

/// <summary>Base locale SQLite de l'application, stockée sur la machine du joueur.</summary>
public class RecallStatsDbContext : DbContext
{
    /// <summary>Compte suivi ; la table ne contient jamais plus d'une ligne.</summary>
    public DbSet<TrackedAccount> TrackedAccounts => Set<TrackedAccount>();

    /// <summary>Dernier état connu de chaque file classée, par joueur.</summary>
    public DbSet<RankedQueueStats> RankedQueueStats => Set<RankedQueueStats>();

    /// <summary>Parties déjà lues chez Riot, toutes files confondues.</summary>
    public DbSet<PlayedMatch> PlayedMatches => Set<PlayedMatch>();

    /// <summary>Historique du rang relevé par l'application.</summary>
    public DbSet<RankSnapshot> RankSnapshots => Set<RankSnapshot>();

    /// <summary>Notes personnelles de matchup.</summary>
    public DbSet<MatchupNote> MatchupNotes => Set<MatchupNote>();

    /// <summary>Débriefs de partie, un par partie et par compte.</summary>
    public DbSet<GameDebrief> GameDebriefs => Set<GameDebrief>();

    /// <summary>Joueurs Diamant I et plus, avec leurs champions de prédilection.</summary>
    public DbSet<TopPlayer> TopPlayers => Set<TopPlayer>();

    /// <summary>Parties des meilleurs joueurs.</summary>
    public DbSet<TopPlayerMatch> TopPlayerMatches => Set<TopPlayerMatch>();

    /// <summary>Matchups dont on cherche les parties.</summary>
    public DbSet<TopPlayerSearch> TopPlayerSearches => Set<TopPlayerSearch>();

    /// <summary>Parties déjà lues pour « Master + ».</summary>
    public DbSet<SweptMatch> SweptMatches => Set<SweptMatch>();

    /// <summary>Initialise le contexte avec ses options (chaîne de connexion, fournisseur).</summary>
    /// <param name="options">Les options du contexte.</param>
    public RecallStatsDbContext(DbContextOptions<RecallStatsDbContext> options)
        : base(options)
    {
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecallStatsDbContext).Assembly);
    }
}
