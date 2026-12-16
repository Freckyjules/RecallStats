using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="PlayedMatch"/> vers la table <c>PlayedMatches</c>.</summary>
public class PlayedMatchConfiguration : IEntityTypeConfiguration<PlayedMatch>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PlayedMatch> builder)
    {
        builder.ToTable("PlayedMatches");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MatchId).IsRequired().HasMaxLength(32);
        builder.Property(m => m.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(m => m.Queue).IsRequired().HasConversion<string>().HasMaxLength(16);

        // SQLite ne sait pas comparer des DateTimeOffset : stockés en entier, ils restent triables et filtrables par période.
        builder.Property(m => m.GameEndAt).IsRequired().HasConversion(new DateTimeOffsetToBinaryConverter());

        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(16);
        builder.Property(m => m.ChampionName).IsRequired().HasMaxLength(32);
        builder.Property(m => m.OpponentChampionName).IsRequired().HasMaxLength(32);

        // Le détail ne sert qu'à l'affichage : une seule colonne JSON suffit, rien n'y est cherché.
        builder.OwnsOne(m => m.Details, details =>
        {
            details.ToJson();
            details.OwnsOne(d => d.Opponent);
        });
        builder.HasIndex(m => new { m.Puuid, m.MatchId }).IsUnique();
        builder.HasIndex(m => new { m.Puuid, m.Queue, m.GameEndAt });
    }
}
