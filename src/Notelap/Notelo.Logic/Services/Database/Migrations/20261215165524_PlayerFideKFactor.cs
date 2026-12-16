using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notelo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261215165524_PlayerFideKFactor : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "FideKFactor",
            table: "Players",
            type: "INTEGER",
            nullable: false,
            defaultValue: 20);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FideKFactor",
            table: "Players");
    }
}
