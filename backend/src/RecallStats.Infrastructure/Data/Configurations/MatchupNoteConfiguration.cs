using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RecallStats.Application.MatchupNotes;
using RecallStats.Domain.Entities;

namespace RecallStats.Infrastructure.Data.Configurations;

/// <summary>Mapping de <see cref="MatchupNote"/> vers la table <c>MatchupNotes</c>.</summary>
public class MatchupNoteConfiguration : IEntityTypeConfiguration<MatchupNote>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<MatchupNote> builder)
    {
        builder.ToTable("MatchupNotes");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Puuid).IsRequired().HasMaxLength(78);
        builder.Property(n => n.ChampionId).IsRequired().HasMaxLength(32);
        builder.Property(n => n.OpponentId).IsRequired().HasMaxLength(32);
        builder.Property(n => n.Role).IsRequired().HasConversion<string>().HasMaxLength(16);
        builder.Property(n => n.Text).IsRequired().HasMaxLength(NoteTexts.MaxLength);

        // Stocké en entier pour que SQLite sache trier les notes par date.
        builder.Property(n => n.OccurredAt).IsRequired().HasConversion(new DateTimeOffsetToBinaryConverter());
        builder.Property(n => n.MatchId).HasMaxLength(32);

        // Une seule note par partie ; SQLite ne compare pas les valeurs absentes entre elles.
        builder.HasIndex(n => new { n.Puuid, n.MatchId }).IsUnique();
        builder.HasIndex(n => new { n.Puuid, n.ChampionId, n.OpponentId, n.Role });
    }
}
