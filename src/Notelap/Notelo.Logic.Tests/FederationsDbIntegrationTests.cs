namespace Notelo.Logic.Tests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;
using Notelo.Logic.Services.Database.Repositories;
using Notelo.Logic.Services.Federations;
using NSubstitute;
using Xunit;

public class FederationsDbIntegrationTests
{
	[Fact]
	public async Task CreateRenameAndDeleteFederationsAndRejectDuplicatesOrReferencedRows()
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

		var federationId = await service.SaveAsync(new FederationModel(0, "  Regional  "));
		Assert.Equal("Regional", Assert.Single(await service.GetAllAsync(), federation => federation.Id == federationId).Name);

		var duplicate = await Assert.ThrowsAsync<DbException>(
			() => service.SaveAsync(new FederationModel(0, " regional ")));
		Assert.Equal(DbErrorEnum.Duplicate, duplicate.Error);

		await service.SaveAsync(new FederationModel(federationId, "Updated"));
		Assert.Equal("Updated", Assert.Single(await service.GetAllAsync(), federation => federation.Id == federationId).Name);
		await service.DeleteAsync(federationId);
		Assert.DoesNotContain(await service.GetAllAsync(), federation => federation.Id == federationId);

		await using (var context = new ContextDb(options))
		{
			context.Tournaments.Add(new TournamentDb
			{
				Name = "Open",
				StartDate = new DateOnly(2026, 1, 1),
				NationalFederationId = FederationDb.FadaId
			});
			await context.SaveChangesAsync();
		}

		var inUse = await Assert.ThrowsAsync<DbException>(() => service.DeleteAsync(FederationDb.FadaId));
		Assert.Equal(DbErrorEnum.InUse, inUse.Error);
	}
}
