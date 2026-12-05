namespace Melo.Logic.Services.Database;

using Microsoft.EntityFrameworkCore;

public class DatabaseService : IDatabaseService
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public DatabaseService(IDbContextFactory<ContextDb> contextFactory)
	{
		this.contextFactory = contextFactory;
	}

	public async Task MigrateAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await context.Database.MigrateAsync();
	}
}
