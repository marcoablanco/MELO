namespace Notelo.Logic.Services.Database.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

[DbContext(typeof(ContextDb))]
[Migration("20261219000000_RoundResultDetails")]
public partial class _20261219000000_RoundResultDetails : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<string>(name: "ByeReason", table: "RoundResults", type: "TEXT", nullable: true);
		migrationBuilder.AddColumn<bool>(name: "ByeWasPlayed", table: "RoundResults", type: "INTEGER", nullable: true);
		migrationBuilder.AddColumn<bool>(name: "ByeAbsent", table: "RoundResults", type: "INTEGER", nullable: true);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.Sql("ALTER TABLE RoundResults DROP COLUMN ByeReason;");
		migrationBuilder.Sql("ALTER TABLE RoundResults DROP COLUMN ByeWasPlayed;");
		migrationBuilder.Sql("ALTER TABLE RoundResults DROP COLUMN ByeAbsent;");
	}
}
