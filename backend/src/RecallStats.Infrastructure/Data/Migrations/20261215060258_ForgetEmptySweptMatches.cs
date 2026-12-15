using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallStats.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ForgetEmptySweptMatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Au premier lancement de « Master + », des parties ont été lues avant que les joueurs Master soient connus : personne n'y a été gardé.
            // On les oublie pour qu'elles soient relues.
            migrationBuilder.Sql("DELETE FROM SweptMatches WHERE MatchId NOT IN (SELECT MatchId FROM TopPlayerMatches WHERE IsMasterGame = 1);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
