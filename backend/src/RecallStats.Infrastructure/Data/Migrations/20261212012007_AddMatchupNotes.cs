using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchupNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MatchupNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    ChampionId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    OpponentId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Text = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    OccurredAt = table.Column<long>(type: "INTEGER", nullable: false),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                    Win = table.Column<bool>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchupNotes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MatchupNotes_Puuid_ChampionId_OpponentId_Role",
                table: "MatchupNotes",
                columns: new[] { "Puuid", "ChampionId", "OpponentId", "Role" });

            migrationBuilder.CreateIndex(
                name: "IX_MatchupNotes_Puuid_MatchId",
                table: "MatchupNotes",
                columns: new[] { "Puuid", "MatchId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MatchupNotes");
        }
    }
}
