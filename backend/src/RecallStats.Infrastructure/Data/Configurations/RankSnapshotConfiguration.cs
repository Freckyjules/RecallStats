using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="RankSnapshot"/> vers la table <c>RankSnapshots</c>.</summary>
public class RankSnapshotConfiguration : IEntityTypeConfiguration<RankSnapshot>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RankSnapshot> builder)
    {
        builder.ToTable("RankSnapshots");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(s => s.Queue).IsRequired().HasConversion<string>().HasMaxLength(16);
        builder.Property(s => s.Tier).IsRequired().HasMaxLength(16);
        builder.Property(s => s.Division).IsRequired().HasMaxLength(4);

        // Stocké en entier pour que SQLite sache trier et filtrer par période.
        builder.Property(s => s.RecordedAt).IsRequired().HasConversion(new DateTimeOffsetToBinaryConverter());

        builder.Property(s => s.MatchId).HasMaxLength(32);
        builder.Property(s => s.ChampionName).HasMaxLength(32);
        builder.HasIndex(s => new { s.Puuid, s.Queue, s.RecordedAt });
    }
}
