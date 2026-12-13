using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTopPlayerSearches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TopPlayerSearches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ChampionId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    ChampionKey = table.Column<int>(type: "INTEGER", nullable: false),
                    OpponentId = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    RequestedAt = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopPlayerSearches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TopPlayerSearches_ChampionId_OpponentId_Role",
                table: "TopPlayerSearches",
                columns: new[] { "ChampionId", "OpponentId", "Role" },
                unique: true);

            // Le classement enregistré s'arrête au Master : il est relu dès le lancement, au lieu d'attendre le lendemain. Les joueurs gardent leurs champions.
            migrationBuilder.Sql("UPDATE TopPlayers SET ListedAt = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TopPlayerSearches");
        }
    }
}
