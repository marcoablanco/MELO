using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Notelo.Logic.Services.Database;

#nullable disable

namespace Notelo.Logic.Services.Database.Migrations;

[DbContext(typeof(ContextDb))]
[Migration("20261218000000_ParticipationAnonymousName")]
public partial class _20261218000000_ParticipationAnonymousName : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<string>(
			name: "AnonymousName",
			table: "Participations",
			type: "TEXT",
			nullable: true);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.Sql("ALTER TABLE Participations DROP COLUMN AnonymousName;");
	}
}
