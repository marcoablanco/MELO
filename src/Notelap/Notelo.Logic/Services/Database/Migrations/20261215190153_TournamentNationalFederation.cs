using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notelo.Logic.Services.Database.Migrations;

/// <inheritdoc />
public partial class _20261215190153_TournamentNationalFederation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "FadaKFactor",
            table: "Tournaments",
            newName: "NationalKFactor");

        migrationBuilder.AddColumn<uint>(
            name: "NationalFederationId",
            table: "Tournaments",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.Sql("UPDATE Tournaments SET NationalFederationId = 2 WHERE IsFada = 1");
        migrationBuilder.Sql("UPDATE Tournaments SET NationalKFactor = NULL WHERE IsFada = 0");
        migrationBuilder.DropColumn(
            name: "IsFada",
            table: "Tournaments");

        migrationBuilder.InsertData(
            table: "Federations",
            columns: new[] { "Id", "Name" },
            values: new object[] { 3u, "FEGAXA" });

        migrationBuilder.CreateIndex(
            name: "IX_Tournaments_NationalFederationId",
            table: "Tournaments",
            column: "NationalFederationId");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Tournaments_NationalFederation",
            table: "Tournaments",
            sql: "\"NationalFederationId\" IS NOT 1 AND (\"NationalFederationId\" IS NOT NULL OR \"NationalKFactor\" IS NULL)");

        migrationBuilder.AddForeignKey(
            name: "FK_Tournaments_Federations_NationalFederationId",
            table: "Tournaments",
            column: "NationalFederationId",
            principalTable: "Federations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Tournaments_Federations_NationalFederationId",
            table: "Tournaments");

        migrationBuilder.DropIndex(
            name: "IX_Tournaments_NationalFederationId",
            table: "Tournaments");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Tournaments_NationalFederation",
            table: "Tournaments");

        migrationBuilder.AddColumn<bool>(
            name: "IsFada",
            table: "Tournaments",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);
        migrationBuilder.Sql("UPDATE Tournaments SET IsFada = 1 WHERE NationalFederationId = 2");
        migrationBuilder.Sql("UPDATE Tournaments SET NationalKFactor = NULL WHERE NationalFederationId IS NOT 2");
        migrationBuilder.DropColumn(
            name: "NationalFederationId",
            table: "Tournaments");
        migrationBuilder.RenameColumn(
            name: "NationalKFactor",
            table: "Tournaments",
            newName: "FadaKFactor");
        migrationBuilder.DeleteData(
            table: "Federations",
            keyColumn: "Id",
            keyValue: 3u);
    }
}
