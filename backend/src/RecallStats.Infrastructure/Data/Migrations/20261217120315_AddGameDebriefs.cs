using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGameDebriefs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameDebriefs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    ChampionId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    OpponentId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    OccurredAt = table.Column<long>(type: "INTEGER", nullable: false),
                    Win = table.Column<bool>(type: "INTEGER", nullable: false),
                    EarlyLane = table.Column<int>(type: "INTEGER", nullable: true),
                    PreSix = table.Column<int>(type: "INTEGER", nullable: true),
                    PostSix = table.Column<int>(type: "INTEGER", nullable: true),
                    WaveManagement = table.Column<int>(type: "INTEGER", nullable: true),
                    AllIn = table.Column<int>(type: "INTEGER", nullable: true),
                    Teamfights = table.Column<int>(type: "INTEGER", nullable: true),
                    Scaling = table.Column<int>(type: "INTEGER", nullable: true),
                    Enjoyment = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameDebriefs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GameDebriefs_Puuid_ChampionId_OpponentId_Role",
                table: "GameDebriefs",
                columns: new[] { "Puuid", "ChampionId", "OpponentId", "Role" });

            migrationBuilder.CreateIndex(
                name: "IX_GameDebriefs_Puuid_MatchId",
                table: "GameDebriefs",
                columns: new[] { "Puuid", "MatchId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameDebriefs");
        }
    }
}
