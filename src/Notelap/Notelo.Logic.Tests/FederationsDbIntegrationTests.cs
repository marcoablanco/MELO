namespace Notelo.Logic.Tests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Federations;
using NSubstitute;
using Xunit;

public class FederationsDbIntegrationTests
{
	[Fact]
	public async Task ReturnsFederationsFromTheApplicationSeedCatalog()
	{
		await using var connection = new SqliteConnection("Data Source=:memory:");
		await connection.OpenAsync();
		var options = new DbContextOptionsBuilder<ContextDb>().UseSqlite(connection).Options;
		await using (var context = new ContextDb(options))
			await context.Database.MigrateAsync();

		var factory = Substitute.For<IDbContextFactory<ContextDb>>();
		factory.CreateDbContextAsync(Arg.Any<CancellationToken>())
			   .Returns(_ => Task.FromResult(new ContextDb(options)));
		using var services = new ServiceCollection()
							 .AddSingleton(factory)
							 .AddSingleton<IFederationsRepository>(serviceProvider => new FederationsRepository(serviceProvider))
							 .BuildServiceProvider();
		var service = new FederationsService(services);

		var federations = await service.GetAllAsync();

		Assert.Collection(federations,
			federation =>
			{
				Assert.Equal(FederationDb.FadaId, federation.Id);
				Assert.Equal("FADA", federation.Name);
			},
			federation =>
			{
				Assert.Equal(FederationDb.FegaxaId, federation.Id);
				Assert.Equal("FEGAXA", federation.Name);
			},
			federation =>
			{
				Assert.Equal(FederationDb.FideId, federation.Id);
				Assert.Equal("FIDE", federation.Name);
			});
	}
}
