using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RankedMatches",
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
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    ChampionName = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RankedMatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RankedQueueStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Puuid = table.Column<string>(type: "TEXT", maxLength: 78, nullable: false),
                    Queue = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    IsRanked = table.Column<bool>(type: "INTEGER", nullable: false),
                    Tier = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Division = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    LeaguePoints = table.Column<int>(type: "INTEGER", nullable: false),
                    Wins = table.Column<int>(type: "INTEGER", nullable: false),
                    Losses = table.Column<int>(type: "INTEGER", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RankedQueueStats", x => x.Id);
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

            migrationBuilder.CreateIndex(
                name: "IX_RankedQueueStats_Puuid_Queue",
                table: "RankedQueueStats",
                columns: new[] { "Puuid", "Queue" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RankedMatches");

            migrationBuilder.DropTable(
                name: "RankedQueueStats");
        }
    }
}
