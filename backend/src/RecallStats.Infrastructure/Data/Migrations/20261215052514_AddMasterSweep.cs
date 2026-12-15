using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterSweep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMaster",
                table: "TopPlayers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "MatchesReadAt",
                table: "TopPlayers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMasterGame",
                table: "TopPlayerMatches",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Toutes les parties déjà lues l'ont été dans la liste d'un spécialiste.
            migrationBuilder.AddColumn<bool>(
                name: "IsSpecialistGame",
                table: "TopPlayerMatches",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateTable(
                name: "SweptMatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Region = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    Patch = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SweptMatches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TopPlayers_Region_IsMaster_MatchesReadAt",
                table: "TopPlayers",
                columns: new[] { "Region", "IsMaster", "MatchesReadAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SweptMatches_MatchId",
                table: "SweptMatches",
                column: "MatchId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SweptMatches_Patch",
                table: "SweptMatches",
                column: "Patch");

            // Les joueurs Master ne sont reconnus qu'à la lecture du classement : on le vieillit d'un jour pour qu'il soit relu tout de suite.
            // Une date est stockée en entier par EF Core : ses ticks divisés par 1 000, décalés de 11 bits ; un jour vaut donc 864 000 000 × 2 048.
            migrationBuilder.Sql("UPDATE TopPlayers SET ListedAt = ListedAt - 864000000 * 2048;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SweptMatches");

            migrationBuilder.DropIndex(
                name: "IX_TopPlayers_Region_IsMaster_MatchesReadAt",
                table: "TopPlayers");

            migrationBuilder.DropColumn(
                name: "IsMaster",
                table: "TopPlayers");

            migrationBuilder.DropColumn(
                name: "MatchesReadAt",
                table: "TopPlayers");

            migrationBuilder.DropColumn(
                name: "IsMasterGame",
                table: "TopPlayerMatches");

            migrationBuilder.DropColumn(
                name: "IsSpecialistGame",
                table: "TopPlayerMatches");
        }
    }
}
