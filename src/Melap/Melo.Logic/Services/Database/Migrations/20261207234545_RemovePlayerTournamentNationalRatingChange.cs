using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261207234545_RemovePlayerTournamentNationalRatingChange : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "NationalRatingChange",
            table: "PlayerTournaments");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "NationalRatingChange",
            table: "PlayerTournaments",
            type: "TEXT",
            nullable: true);
    }
}
