using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRankSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RankSnapshots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    Queue = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Tier = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Division = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    LeaguePoints = table.Column<int>(type: "INTEGER", nullable: false),
                    RecordedAt = table.Column<long>(type: "INTEGER", nullable: false),
                    MatchId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                    Win = table.Column<bool>(type: "INTEGER", nullable: true),
                    ChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RankSnapshots", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RankSnapshots_Puuid_Queue_RecordedAt",
                table: "RankSnapshots",
                columns: new[] { "Puuid", "Queue", "RecordedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RankSnapshots");
        }
    }
}
