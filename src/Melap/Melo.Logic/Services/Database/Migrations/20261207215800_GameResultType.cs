using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261207215800_GameResultType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TEMP TABLE "__GameResultValidation" (
                "Result" TEXT CONSTRAINT "Unrecognized TournamentGames.Result" CHECK (
                    "Result" IN ('1', '½', '1/2', '0', '', '+', '-', '+/-', '-/+', '- ½', '- 0', '- 1')
                )
            );
            INSERT INTO "__GameResultValidation" ("Result")
            SELECT TRIM("Result") FROM "TournamentGames";
            DROP TABLE "__GameResultValidation";
            CREATE TABLE "__NewTournamentGames" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_TournamentGames" PRIMARY KEY AUTOINCREMENT,
                "PlayerTournamentId" INTEGER NOT NULL,
                "Round" INTEGER NOT NULL,
                "Opponent" TEXT NOT NULL,
                "Result" INTEGER NULL,
                "OpponentFideRating" INTEGER NULL,
                "OpponentNationalRating" INTEGER NULL,
                CONSTRAINT "FK_TournamentGames_PlayerTournaments_PlayerTournamentId"
                    FOREIGN KEY ("PlayerTournamentId") REFERENCES "PlayerTournaments" ("Id") ON DELETE CASCADE
            );
            INSERT INTO "__NewTournamentGames"
                ("Id", "PlayerTournamentId", "Round", "Opponent", "Result", "OpponentFideRating", "OpponentNationalRating")
            SELECT "Id", "PlayerTournamentId", "Round", "Opponent",
                CASE TRIM("Result")
                    WHEN '1' THEN 2
                    WHEN '½' THEN 1
                    WHEN '1/2' THEN 1
                    WHEN '0' THEN 0
                    ELSE NULL
                END,
                "OpponentFideRating", "OpponentNationalRating"
            FROM "TournamentGames";
            DROP TABLE "TournamentGames";
            ALTER TABLE "__NewTournamentGames" RENAME TO "TournamentGames";
            CREATE UNIQUE INDEX "IX_TournamentGames_PlayerTournamentId_Round"
                ON "TournamentGames" ("PlayerTournamentId", "Round");
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TEMP TABLE "__GameResultValidation" (
                "Result" INTEGER CONSTRAINT "Unrecognized TournamentGames.Result"
                    CHECK ("Result" IS NULL OR "Result" IN (0, 1, 2))
            );
            INSERT INTO "__GameResultValidation" ("Result") SELECT "Result" FROM "TournamentGames";
            DROP TABLE "__GameResultValidation";
            CREATE TABLE "__NewTournamentGames" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_TournamentGames" PRIMARY KEY AUTOINCREMENT,
                "PlayerTournamentId" INTEGER NOT NULL,
                "Round" INTEGER NOT NULL,
                "Opponent" TEXT NOT NULL,
                "Result" TEXT NOT NULL,
                "OpponentFideRating" INTEGER NULL,
                "OpponentNationalRating" INTEGER NULL,
                CONSTRAINT "FK_TournamentGames_PlayerTournaments_PlayerTournamentId"
                    FOREIGN KEY ("PlayerTournamentId") REFERENCES "PlayerTournaments" ("Id") ON DELETE CASCADE
            );
            INSERT INTO "__NewTournamentGames"
                ("Id", "PlayerTournamentId", "Round", "Opponent", "Result", "OpponentFideRating", "OpponentNationalRating")
            SELECT "Id", "PlayerTournamentId", "Round", "Opponent",
                CASE "Result" WHEN 2 THEN '1' WHEN 1 THEN '½' WHEN 0 THEN '0' ELSE '' END,
                "OpponentFideRating", "OpponentNationalRating"
            FROM "TournamentGames";
            DROP TABLE "TournamentGames";
            ALTER TABLE "__NewTournamentGames" RENAME TO "TournamentGames";
            CREATE UNIQUE INDEX "IX_TournamentGames_PlayerTournamentId_Round"
                ON "TournamentGames" ("PlayerTournamentId", "Round");
            """);
    }
}
