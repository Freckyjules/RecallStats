using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="RankedQueueStats"/> vers la table <c>RankedQueueStats</c>.</summary>
public class RankedQueueStatsConfiguration : IEntityTypeConfiguration<RankedQueueStats>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<RankedQueueStats> builder)
    {
        builder.ToTable("RankedQueueStats");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(s => s.Queue).IsRequired().HasConversion<string>().HasMaxLength(16);
        builder.Property(s => s.Tier).IsRequired().HasMaxLength(16);
        builder.Property(s => s.Division).IsRequired().HasMaxLength(4);
        builder.Property(s => s.UpdatedAt).IsRequired();
        builder.HasIndex(s => new { s.Puuid, s.Queue }).IsUnique();
    }
}
