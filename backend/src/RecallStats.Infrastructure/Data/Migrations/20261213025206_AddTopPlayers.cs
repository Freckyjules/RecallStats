using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTopPlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TopPlayerMatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    Region = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    Patch = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    Win = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsRemake = table.Column<bool>(type: "INTEGER", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    ChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false, collation: "NOCASE"),
                    OpponentChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false, collation: "NOCASE"),
                    PurchasedItems = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopPlayerMatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TopPlayers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    Region = table.Column<string>(type: "TEXT", maxLength: 8, nullable: false),
                    LeaguePoints = table.Column<int>(type: "INTEGER", nullable: false),
                    ListedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    SurveyedAt = table.Column<long>(type: "INTEGER", nullable: true),
                    SpecialtyKeys = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopPlayers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TopPlayerMatches_ChampionName_OpponentChampionName_Role",
                table: "TopPlayerMatches",
                columns: new[] { "ChampionName", "OpponentChampionName", "Role" });

            migrationBuilder.CreateIndex(
                name: "IX_TopPlayerMatches_Puuid_MatchId",
                table: "TopPlayerMatches",
                columns: new[] { "Puuid", "MatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopPlayers_Region_Puuid",
                table: "TopPlayers",
                columns: new[] { "Region", "Puuid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopPlayers_Region_SurveyedAt",
                table: "TopPlayers",
                columns: new[] { "Region", "SurveyedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TopPlayerMatches");

            migrationBuilder.DropTable(
                name: "TopPlayers");
        }
    }
}
