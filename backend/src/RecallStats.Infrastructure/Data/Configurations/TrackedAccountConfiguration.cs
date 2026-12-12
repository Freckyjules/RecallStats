using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="TrackedAccount"/> vers la table <c>TrackedAccounts</c>.</summary>
public class TrackedAccountConfiguration : IEntityTypeConfiguration<TrackedAccount>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TrackedAccount> builder)
    {
        builder.ToTable("TrackedAccounts");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(a => a.GameName).IsRequired().HasMaxLength(32);
        builder.Property(a => a.TagLine).IsRequired().HasMaxLength(8);
        builder.Property(a => a.Region).IsRequired().HasMaxLength(8);
        builder.Property(a => a.TrackedAt).IsRequired();
        builder.Property(a => a.IsCurrent).IsRequired();
        builder.HasIndex(a => a.Puuid).IsUnique();
        builder.Ignore(a => a.RiotId);
    }
}
