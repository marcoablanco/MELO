using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261207121312_TournamentRatings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_PlayerTournaments_ChrTournamentId_ChrPlayerNumber",
            table: "PlayerTournaments");

        migrationBuilder.DropIndex(
            name: "IX_PlayerTournaments_ProfileId_ChrTournamentId",
            table: "PlayerTournaments");

        migrationBuilder.AddColumn<decimal>(
            name: "FideRatingChange",
            table: "PlayerTournaments",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "NationalRatingChange",
            table: "PlayerTournaments",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<uint>(
            name: "TournamentId",
            table: "PlayerTournaments",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0u);

        migrationBuilder.CreateTable(
            name: "Tournaments",
            columns: table => new
            {
                Id = table.Column<uint>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ChrTournamentId = table.Column<string>(type: "TEXT", nullable: false),
                TournamentName = table.Column<string>(type: "TEXT", nullable: false),
                IsFide = table.Column<bool>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tournaments", x => x.Id);
            });

        migrationBuilder.Sql("""
            INSERT INTO "Tournaments" ("ChrTournamentId", "TournamentName")
            SELECT p."ChrTournamentId", p."TournamentName"
            FROM "PlayerTournaments" AS p
            WHERE p."ChrTournamentId" IS NOT NULL
              AND p."Id" = (
                  SELECT p2."Id" FROM "PlayerTournaments" AS p2
                  WHERE p2."ChrTournamentId" = p."ChrTournamentId"
                  ORDER BY p2."UpdatedAt" DESC, p2."Id" DESC LIMIT 1
              );
            """);

        migrationBuilder.Sql("""
            UPDATE "PlayerTournaments"
            SET "TournamentId" = (
                SELECT t."Id" FROM "Tournaments" AS t
                WHERE t."ChrTournamentId" = "PlayerTournaments"."ChrTournamentId"
            );
            """);

        migrationBuilder.DropColumn(
            name: "TournamentName",
            table: "PlayerTournaments");

        migrationBuilder.DropColumn(
            name: "ChrTournamentId",
            table: "PlayerTournaments");

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_ProfileId_TournamentId",
            table: "PlayerTournaments",
            columns: new[] { "ProfileId", "TournamentId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_TournamentId_ChrPlayerNumber",
            table: "PlayerTournaments",
            columns: new[] { "TournamentId", "ChrPlayerNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tournaments_ChrTournamentId",
            table: "Tournaments",
            column: "ChrTournamentId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_PlayerTournaments_Tournaments_TournamentId",
            table: "PlayerTournaments",
            column: "TournamentId",
            principalTable: "Tournaments",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("PRAGMA foreign_keys = OFF;", suppressTransaction: true);

        migrationBuilder.DropForeignKey(
            name: "FK_PlayerTournaments_Tournaments_TournamentId",
            table: "PlayerTournaments");

        migrationBuilder.DropIndex(
            name: "IX_PlayerTournaments_ProfileId_TournamentId",
            table: "PlayerTournaments");

        migrationBuilder.DropIndex(
            name: "IX_PlayerTournaments_TournamentId_ChrPlayerNumber",
            table: "PlayerTournaments");

        migrationBuilder.AddColumn<string>(
            name: "TournamentName",
            table: "PlayerTournaments",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "ChrTournamentId",
            table: "PlayerTournaments",
            type: "TEXT",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE "PlayerTournaments"
            SET "ChrTournamentId" = (SELECT t."ChrTournamentId" FROM "Tournaments" AS t WHERE t."Id" = "PlayerTournaments"."TournamentId"),
                "TournamentName" = (SELECT t."TournamentName" FROM "Tournaments" AS t WHERE t."Id" = "PlayerTournaments"."TournamentId");
            """);

        migrationBuilder.DropColumn(
            name: "FideRatingChange",
            table: "PlayerTournaments");

        migrationBuilder.DropColumn(
            name: "NationalRatingChange",
            table: "PlayerTournaments");

        migrationBuilder.DropColumn(
            name: "TournamentId",
            table: "PlayerTournaments");

        migrationBuilder.DropTable(
            name: "Tournaments");

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_ChrTournamentId_ChrPlayerNumber",
            table: "PlayerTournaments",
            columns: new[] { "ChrTournamentId", "ChrPlayerNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PlayerTournaments_ProfileId_ChrTournamentId",
            table: "PlayerTournaments",
            columns: new[] { "ProfileId", "ChrTournamentId" },
            unique: true);

        migrationBuilder.Sql("PRAGMA foreign_keys = ON;", suppressTransaction: true);
    }
}
