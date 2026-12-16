using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notelo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261215184937_UniqueTournamentName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Tournaments",
            type: "TEXT",
            nullable: false,
            collation: "TOURNAMENT_NAME",
            oldClrType: typeof(string),
            oldType: "TEXT");

        migrationBuilder.CreateIndex(
            name: "IX_Tournaments_Name",
            table: "Tournaments",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Tournaments_Name",
            table: "Tournaments");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Tournaments",
            type: "TEXT",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldCollation: "TOURNAMENT_NAME");
    }
}
