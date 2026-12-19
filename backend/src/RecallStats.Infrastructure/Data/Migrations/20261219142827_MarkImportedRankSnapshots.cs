using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MarkImportedRankSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsImported",
                table: "RankSnapshots",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Les relevés de l'application sont ajoutés dans l'ordre du temps : un relevé ajouté après un plus récent vient d'un import (ADR 0021).
            migrationBuilder.Sql("""
                UPDATE RankSnapshots SET IsImported = 1
                WHERE EXISTS (
                    SELECT 1 FROM RankSnapshots AS earlier
                    WHERE earlier.Puuid = RankSnapshots.Puuid AND earlier.Queue = RankSnapshots.Queue
                        AND earlier.Id < RankSnapshots.Id AND earlier.RecordedAt > RankSnapshots.RecordedAt);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsImported",
                table: "RankSnapshots");
        }
    }
}
