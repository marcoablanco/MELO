using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261207224242_GameRatingChanges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "FideRatingChange",
            table: "TournamentGames",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "NationalRatingChange",
            table: "TournamentGames",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FideRatingChange",
            table: "TournamentGames");

        migrationBuilder.DropColumn(
            name: "NationalRatingChange",
            table: "TournamentGames");
    }
}
