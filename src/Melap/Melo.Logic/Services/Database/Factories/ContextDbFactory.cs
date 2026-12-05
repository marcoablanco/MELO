namespace Melo.Logic.Services.Database.Factories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class ContextDbFactory : IDesignTimeDbContextFactory<ContextDb>
{
	public ContextDb CreateDbContext(string[] args)
	{
		var options = new DbContextOptionsBuilder<ContextDb>()
			.UseSqlite("Data Source=melo.db")
			.Options;

		return new ContextDb(options);
	}
}
