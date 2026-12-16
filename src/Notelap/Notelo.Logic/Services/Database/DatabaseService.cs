namespace Notelo.Logic.Services.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public class DatabaseService : IDatabaseService
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public DatabaseService(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task MigrateAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await context.Database.MigrateAsync();
	}
}
