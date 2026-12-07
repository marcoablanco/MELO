using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261207175853_TournamentTimeControl : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<TimeSpan>(
            name: "GameDuration",
            table: "Tournaments",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<TimeSpan>(
            name: "GameIncrement",
            table: "Tournaments",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "NationalKFactor",
            table: "Tournaments",
            type: "INTEGER",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "GameDuration",
            table: "Tournaments");

        migrationBuilder.DropColumn(
            name: "GameIncrement",
            table: "Tournaments");

        migrationBuilder.DropColumn(
            name: "NationalKFactor",
            table: "Tournaments");
    }
}
