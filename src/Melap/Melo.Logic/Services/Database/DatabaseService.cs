namespace Melo.Logic.Services.Database;

using Microsoft.EntityFrameworkCore;

public sealed class DatabaseService : IDatabaseService
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public DatabaseService(IDbContextFactory<ContextDb> contextFactory)
	{
		this.contextFactory = contextFactory;
	}

	public async Task MigrateAsync(CancellationToken cancellationToken = default)
	{
		await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
		await context.Database.MigrateAsync(cancellationToken);
	}
}
