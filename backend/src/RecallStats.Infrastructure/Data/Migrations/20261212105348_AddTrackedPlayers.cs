using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackedPlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCurrent",
                table: "TrackedAccounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Jusqu'ici, la table ne gardait que le compte affiché.
            migrationBuilder.Sql("UPDATE TrackedAccounts SET IsCurrent = 1");

            migrationBuilder.CreateIndex(
                name: "IX_TrackedAccounts_Puuid",
                table: "TrackedAccounts",
                column: "Puuid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrackedAccounts_Puuid",
                table: "TrackedAccounts");

            migrationBuilder.DropColumn(
                name: "IsCurrent",
                table: "TrackedAccounts");
        }
    }
}
