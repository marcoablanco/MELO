using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Notelo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261213070239_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Federations",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false, collation: "NOCASE")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Federations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Players",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                BirthYear = table.Column<int>(type: "INTEGER", nullable: true),
                Gender = table.Column<string>(type: "TEXT", nullable: true),
                Club = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Players", x => x.Id);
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
            name: "Tournaments",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                StartDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                EndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Location = table.Column<string>(type: "TEXT", nullable: true),
                GameDuration = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                GameIncrement = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                IsFide = table.Column<bool>(type: "INTEGER", nullable: false),
                IsFada = table.Column<bool>(type: "INTEGER", nullable: false),
                FadaKFactor = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tournaments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PlayerIdentifiers",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PlayerId = table.Column<uint>(type: "INTEGER", nullable: false),
                FederationId = table.Column<uint>(type: "INTEGER", nullable: false),
                Identifier = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PlayerIdentifiers", x => x.Id);
                table.ForeignKey(
                    name: "FK_PlayerIdentifiers_Federations_FederationId",
                    column: x => x.FederationId,
                    principalTable: "Federations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PlayerIdentifiers_Players_PlayerId",
                    column: x => x.PlayerId,
                    principalTable: "Players",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Participations",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TournamentId = table.Column<uint>(type: "INTEGER", nullable: false),
                PlayerId = table.Column<uint>(type: "INTEGER", nullable: true),
                Club = table.Column<string>(type: "TEXT", nullable: true),
                FideRating = table.Column<int>(type: "INTEGER", nullable: true),
                FadaRating = table.Column<int>(type: "INTEGER", nullable: true),
                FideKFactor = table.Column<int>(type: "INTEGER", nullable: true),
                FadaKFactor = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Participations", x => x.Id);
                table.UniqueConstraint("AK_Participations_Id_TournamentId", x => new { x.Id, x.TournamentId });
                table.ForeignKey(
                    name: "FK_Participations_Players_PlayerId",
                    column: x => x.PlayerId,
                    principalTable: "Players",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Participations_Tournaments_TournamentId",
                    column: x => x.TournamentId,
                    principalTable: "Tournaments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Rounds",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TournamentId = table.Column<uint>(type: "INTEGER", nullable: false),
                Number = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rounds", x => x.Id);
                table.UniqueConstraint("AK_Rounds_Id_TournamentId", x => new { x.Id, x.TournamentId });
                table.ForeignKey(
                    name: "FK_Rounds_Tournaments_TournamentId",
                    column: x => x.TournamentId,
                    principalTable: "Tournaments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Games",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RoundId = table.Column<uint>(type: "INTEGER", nullable: false),
                Outcome = table.Column<int>(type: "INTEGER", nullable: true),
                WasPlayed = table.Column<bool>(type: "INTEGER", nullable: true),
                FirstAbsent = table.Column<bool>(type: "INTEGER", nullable: true),
                SecondAbsent = table.Column<bool>(type: "INTEGER", nullable: true),
                CountsForFide = table.Column<bool>(type: "INTEGER", nullable: true),
                CountsForFada = table.Column<bool>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Games", x => x.Id);
                table.UniqueConstraint("AK_Games_Id_RoundId", x => new { x.Id, x.RoundId });
                table.ForeignKey(
                    name: "FK_Games_Rounds_RoundId",
                    column: x => x.RoundId,
                    principalTable: "Rounds",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoundResults",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TournamentId = table.Column<uint>(type: "INTEGER", nullable: false),
                RoundId = table.Column<uint>(type: "INTEGER", nullable: false),
                ParticipationId = table.Column<uint>(type: "INTEGER", nullable: false),
                GameId = table.Column<uint>(type: "INTEGER", nullable: true),
                GameSide = table.Column<int>(type: "INTEGER", nullable: true),
                ByeType = table.Column<string>(type: "TEXT", nullable: true),
                ByePoints = table.Column<decimal>(type: "TEXT", nullable: true),
                FideRatingChange = table.Column<decimal>(type: "TEXT", nullable: true),
                FadaRatingChange = table.Column<decimal>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoundResults", x => x.Id);
                table.CheckConstraint("CK_RoundResults_GameSide", "(\"GameId\" IS NULL AND \"GameSide\" IS NULL) OR (\"GameId\" IS NOT NULL AND \"GameSide\" IS NOT NULL AND \"GameSide\" IN (1, 2))");
                table.ForeignKey(
                    name: "FK_RoundResults_Games_GameId_RoundId",
                    columns: x => new { x.GameId, x.RoundId },
                    principalTable: "Games",
                    principalColumns: new[] { "Id", "RoundId" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RoundResults_Participations_ParticipationId_TournamentId",
                    columns: x => new { x.ParticipationId, x.TournamentId },
                    principalTable: "Participations",
                    principalColumns: new[] { "Id", "TournamentId" },
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RoundResults_Rounds_RoundId_TournamentId",
                    columns: x => new { x.RoundId, x.TournamentId },
                    principalTable: "Rounds",
                    principalColumns: new[] { "Id", "TournamentId" },
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Federations",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1u, "FIDE" },
                { 2u, "FADA" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Federations_Name",
            table: "Federations",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Games_RoundId",
            table: "Games",
            column: "RoundId");

        migrationBuilder.CreateIndex(
            name: "IX_Participations_PlayerId",
            table: "Participations",
            column: "PlayerId");

        migrationBuilder.CreateIndex(
            name: "IX_Participations_TournamentId_PlayerId",
            table: "Participations",
            columns: new[] { "TournamentId", "PlayerId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PlayerIdentifiers_FederationId_Identifier",
            table: "PlayerIdentifiers",
            columns: new[] { "FederationId", "Identifier" });

        migrationBuilder.CreateIndex(
            name: "IX_PlayerIdentifiers_PlayerId_FederationId",
            table: "PlayerIdentifiers",
            columns: new[] { "PlayerId", "FederationId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RoundResults_GameId_GameSide",
            table: "RoundResults",
            columns: new[] { "GameId", "GameSide" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RoundResults_GameId_RoundId",
            table: "RoundResults",
            columns: new[] { "GameId", "RoundId" });

        migrationBuilder.CreateIndex(
            name: "IX_RoundResults_ParticipationId_TournamentId",
            table: "RoundResults",
            columns: new[] { "ParticipationId", "TournamentId" });

        migrationBuilder.CreateIndex(
            name: "IX_RoundResults_RoundId_ParticipationId",
            table: "RoundResults",
            columns: new[] { "RoundId", "ParticipationId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RoundResults_RoundId_TournamentId",
            table: "RoundResults",
            columns: new[] { "RoundId", "TournamentId" });

        migrationBuilder.CreateIndex(
            name: "IX_Rounds_TournamentId_Number",
            table: "Rounds",
            columns: new[] { "TournamentId", "Number" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PlayerIdentifiers");

        migrationBuilder.DropTable(
            name: "RoundResults");

        migrationBuilder.DropTable(
            name: "Settings");

        migrationBuilder.DropTable(
            name: "Federations");

        migrationBuilder.DropTable(
            name: "Games");

        migrationBuilder.DropTable(
            name: "Participations");

        migrationBuilder.DropTable(
            name: "Rounds");

        migrationBuilder.DropTable(
            name: "Players");

        migrationBuilder.DropTable(
            name: "Tournaments");
    }
}
