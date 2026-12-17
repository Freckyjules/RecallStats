using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="GameDebrief"/> vers la table <c>GameDebriefs</c>.</summary>
public class GameDebriefConfiguration : IEntityTypeConfiguration<GameDebrief>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<GameDebrief> builder)
    {
        builder.ToTable("GameDebriefs");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(d => d.MatchId).IsRequired().HasMaxLength(32);
        builder.Property(d => d.ChampionId).IsRequired().HasMaxLength(32);
        builder.Property(d => d.OpponentId).IsRequired().HasMaxLength(32);
        builder.Property(d => d.Role).IsRequired().HasConversion<string>().HasMaxLength(16);

        // Stocké en entier pour que SQLite sache trier les débriefs par date.
        builder.Property(d => d.OccurredAt).IsRequired().HasConversion(new DateTimeOffsetToBinaryConverter());

        // Les notes vont dans la même table, une colonne par critère.
        builder.OwnsOne(d => d.Ratings, ratings =>
        {
            ratings.Property(r => r.EarlyLane).HasColumnName("EarlyLane");
            ratings.Property(r => r.PreSix).HasColumnName("PreSix");
            ratings.Property(r => r.PostSix).HasColumnName("PostSix");
            ratings.Property(r => r.WaveManagement).HasColumnName("WaveManagement");
            ratings.Property(r => r.AllIn).HasColumnName("AllIn");
            ratings.Property(r => r.Teamfights).HasColumnName("Teamfights");
            ratings.Property(r => r.Scaling).HasColumnName("Scaling");
            ratings.Property(r => r.Enjoyment).HasColumnName("Enjoyment");
        });
        builder.Navigation(d => d.Ratings).IsRequired();

        builder.HasIndex(d => new { d.Puuid, d.MatchId }).IsUnique();
        builder.HasIndex(d => new { d.Puuid, d.ChampionId, d.OpponentId, d.Role });
    }
}
