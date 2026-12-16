namespace Notelo.Logic.Tests;

using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

public class DatabaseServiceTests : BaseService
{
	[Fact]
	public async Task MigrateAsyncAppliesInitialMigrationAndPreservesDataWhenRepeated()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>()
					  .UseSqlite(connection)
					  .Options;

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			.Returns(_ => Task.FromResult(new ContextDb(options)));
		using var serviceProvider = new ServiceCollection()
			.AddSingleton(factory)
			.BuildServiceProvider();
		var service = new DatabaseService(serviceProvider);

		await service.MigrateAsync();

		await using (var context = new ContextDb(options))
		{
			context.Players.Add(new PlayerDb { Name = "Alex" });
			await context.SaveChangesAsync();
		}

		await service.MigrateAsync();

		await using var verificationContext = new ContextDb(options);
		Assert.Equal(verificationContext.Database.GetMigrations(), await verificationContext.Database.GetAppliedMigrationsAsync());
		Assert.Empty(await verificationContext.Database.GetPendingMigrationsAsync());
		Assert.False(verificationContext.Database.HasPendingModelChanges());

		var player = Assert.Single(await verificationContext.Players.ToListAsync());
		Assert.Equal("Alex", player.Name);
	}

	[Fact]
	public async Task MigrateAsyncPropagatesFactoryErrors()
	{
		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			.Returns(_ => Task.FromException<ContextDb>(new InvalidOperationException("Database unavailable.")));
		using var serviceProvider = new ServiceCollection()
			.AddSingleton(factory)
			.BuildServiceProvider();
		var service = new DatabaseService(serviceProvider);

		await Assert.ThrowsAsync<InvalidOperationException>(() => service.MigrateAsync());
	}
}
