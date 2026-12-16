namespace Notelo.Logic.Services.Database.Factories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class ContextDbFactory : IDesignTimeDbContextFactory<ContextDb>
{
	public ContextDb CreateDbContext(string[] args)
	{
		var options = new DbContextOptionsBuilder<ContextDb>()
			.UseSqlite("Data Source=notelo.db")
			.Options;

		return new ContextDb(options);
	}
}
