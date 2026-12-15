using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="TopPlayer"/> vers la table <c>TopPlayers</c>.</summary>
public class TopPlayerConfiguration : IEntityTypeConfiguration<TopPlayer>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TopPlayer> builder)
    {
        builder.ToTable("TopPlayers");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(p => p.Region).IsRequired().HasMaxLength(8);

        // SQLite ne sait pas comparer des DateTimeOffset : stockés en entier, ils restent triables.
        builder.Property(p => p.ListedAt).IsRequired().HasConversion(new DateTimeOffsetToBinaryConverter());
        builder.Property(p => p.SurveyedAt).HasConversion(new DateTimeOffsetToBinaryConverter());
        builder.HasIndex(p => new { p.Region, p.Puuid }).IsUnique();
        builder.Property(p => p.MatchesReadAt).HasConversion(new DateTimeOffsetToBinaryConverter());
        builder.HasIndex(p => new { p.Region, p.SurveyedAt });
        builder.HasIndex(p => new { p.Region, p.IsMaster, p.MatchesReadAt });
    }
}
