using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="TopPlayerSearch"/> vers la table <c>TopPlayerSearches</c>.</summary>
public class TopPlayerSearchConfiguration : IEntityTypeConfiguration<TopPlayerSearch>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TopPlayerSearch> builder)
    {
        builder.ToTable("TopPlayerSearches");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.ChampionId).IsRequired().HasMaxLength(32);
        builder.Property(s => s.OpponentId).IsRequired().HasMaxLength(32);
        builder.Property(s => s.Role).IsRequired().HasConversion<string>().HasMaxLength(16);
        builder.Property(s => s.RequestedAt).IsRequired().HasConversion(new DateTimeOffsetToBinaryConverter());
        builder.HasIndex(s => new { s.ChampionId, s.OpponentId, s.Role }).IsUnique();
    }
}
