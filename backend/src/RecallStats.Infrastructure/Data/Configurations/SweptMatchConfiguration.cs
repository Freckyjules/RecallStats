using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="SweptMatch"/> vers la table <c>SweptMatches</c>.</summary>
public class SweptMatchConfiguration : IEntityTypeConfiguration<SweptMatch>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SweptMatch> builder)
    {
        builder.ToTable("SweptMatches");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MatchId).IsRequired().HasMaxLength(32);
        builder.Property(m => m.Region).IsRequired().HasMaxLength(8);
        builder.Property(m => m.Patch).IsRequired().HasMaxLength(8);
        builder.HasIndex(m => m.MatchId).IsUnique();
        builder.HasIndex(m => m.Patch);
    }
}
