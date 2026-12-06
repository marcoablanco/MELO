using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261205203938_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Profiles",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Profiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Settings",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false),
                AnalyticsConsent = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Settings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PlayerTournaments",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProfileId = table.Column<uint>(type: "INTEGER", nullable: true),
                ChrTournamentId = table.Column<string>(type: "TEXT", nullable: true),
                ChrPlayerNumber = table.Column<string>(type: "TEXT", nullable: true),
                TournamentName = table.Column<string>(type: "TEXT", nullable: false),
                PlayerName = table.Column<string>(type: "TEXT", nullable: false),
                ChrUrl = table.Column<string>(type: "TEXT", nullable: false),
                FideRating = table.Column<int>(type: "INTEGER", nullable: true),
                NationalRating = table.Column<int>(type: "INTEGER", nullable: true),
                StartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                EndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Location = table.Column<string>(type: "TEXT", nullable: true),
                UpdatedAt = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PlayerTournaments", x => x.Id);
                table.ForeignKey(
                    name: "FK_PlayerTournaments_Profiles_ProfileId",
                    column: x => x.ProfileId,
                    principalTable: "Profiles",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "TournamentGames",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PlayerTournamentId = table.Column<uint>(type: "INTEGER", nullable: false),
                Round = table.Column<int>(type: "INTEGER", nullable: false),
                Opponent = table.Column<string>(type: "TEXT", nullable: false),
                Result = table.Column<string>(type: "TEXT", nullable: false),
                OpponentFideRating = table.Column<int>(type: "INTEGER", nullable: true),
                OpponentNationalRating = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TournamentGames", x => x.Id);
                table.ForeignKey(
                    name: "FK_TournamentGames_PlayerTournaments_PlayerTournamentId",
                    column: x => x.PlayerTournamentId,
                    principalTable: "PlayerTournaments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_ProfileId_ChrTournamentId",
            table: "PlayerTournaments",
            columns: new[] { "ProfileId", "ChrTournamentId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_ProfileId_UpdatedAt",
            table: "PlayerTournaments",
            columns: new[] { "ProfileId", "UpdatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_ChrTournamentId_ChrPlayerNumber",
            table: "PlayerTournaments",
            columns: new[] { "ChrTournamentId", "ChrPlayerNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Profiles_IsActive",
            table: "Profiles",
            column: "IsActive",
            unique: true,
            filter: "\"IsActive\" = 1");

        migrationBuilder.CreateIndex(
            name: "IX_TournamentGames_PlayerTournamentId_Round",
            table: "TournamentGames",
            columns: new[] { "PlayerTournamentId", "Round" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Settings");

        migrationBuilder.DropTable(
            name: "TournamentGames");

        migrationBuilder.DropTable(
            name: "PlayerTournaments");

        migrationBuilder.DropTable(
            name: "Profiles");
    }
}
