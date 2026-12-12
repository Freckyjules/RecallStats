using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceRankedMatchesWithPlayedMatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RankedMatches");

            migrationBuilder.CreateTable(
                name: "PlayedMatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    Queue = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    GameEndAt = table.Column<long>(type: "INTEGER", nullable: false),
                    Win = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsRemake = table.Column<bool>(type: "INTEGER", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    ChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    OpponentChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayedMatches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayedMatches_Puuid_MatchId",
                table: "PlayedMatches",
                columns: new[] { "Puuid", "MatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayedMatches_Puuid_Queue_GameEndAt",
                table: "PlayedMatches",
                columns: new[] { "Puuid", "Queue", "GameEndAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayedMatches");

            migrationBuilder.CreateTable(
                name: "RankedMatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    GameEndAt = table.Column<long>(type: "INTEGER", nullable: false),
                    IsRemake = table.Column<bool>(type: "INTEGER", nullable: false),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    Queue = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Win = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RankedMatches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RankedMatches_Puuid_MatchId",
                table: "RankedMatches",
                columns: new[] { "Puuid", "MatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RankedMatches_Puuid_Queue_GameEndAt",
                table: "RankedMatches",
                columns: new[] { "Puuid", "Queue", "GameEndAt" });
        }
    }
}
