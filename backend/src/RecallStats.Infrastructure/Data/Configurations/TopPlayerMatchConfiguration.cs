using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="TopPlayerMatch"/> vers la table <c>TopPlayerMatches</c>.</summary>
public class TopPlayerMatchConfiguration : IEntityTypeConfiguration<TopPlayerMatch>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TopPlayerMatch> builder)
    {
        builder.ToTable("TopPlayerMatches");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MatchId).IsRequired().HasMaxLength(32);
        builder.Property(m => m.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(m => m.Region).IsRequired().HasMaxLength(8);
        builder.Property(m => m.Patch).IsRequired().HasMaxLength(8);
        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(16);

        // Riot n'écrit pas toujours un identifiant avec la même casse d'une API à l'autre (FiddleSticks, Fiddlesticks).
        builder.Property(m => m.ChampionName).IsRequired().HasMaxLength(32).UseCollation("NOCASE");
        builder.Property(m => m.OpponentChampionName).IsRequired().HasMaxLength(32).UseCollation("NOCASE");
        builder.HasIndex(m => new { m.Puuid, m.MatchId }).IsUnique();
        builder.HasIndex(m => new { m.ChampionName, m.OpponentChampionName, m.Role });
    }
}
