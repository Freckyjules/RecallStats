using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCreepScoreGapAt15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreepScoreGapAt15",
                table: "PlayedMatches",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLaneGapRead",
                table: "PlayedMatches",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreepScoreGapAt15",
                table: "PlayedMatches");

            migrationBuilder.DropColumn(
                name: "IsLaneGapRead",
                table: "PlayedMatches");
        }
    }
}
