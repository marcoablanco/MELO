using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Notelo.Logic.Services.Database;

#nullable disable

namespace Notelo.Logic.Services.Database.Migrations;

[DbContext(typeof(ContextDb))]
[Migration("20261217000000_PlayerFavorites")]
public partial class _20261217000000_PlayerFavorites : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<bool>(
			name: "IsFavorite",
			table: "Players",
			type: "INTEGER",
			nullable: false,
			defaultValue: false);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropColumn(
			name: "IsFavorite",
			table: "Players");
	}
}
