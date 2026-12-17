namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Database.Models;

internal class FederationsRepository : IFederationsRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public FederationsRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<List<FederationModel>> GetAllAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var federations = await context.Federations.AsNoTracking()
										.OrderBy(federation => federation.Name)
										.ThenBy(federation => federation.Id)
										.ToListAsync();
		return federations.Select(federation => new FederationModel(federation.Id, federation.Name)).ToList();
	}

	public async Task<uint> SaveAsync(FederationModel federation)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		FederationDb entity;
		if (federation.Id == 0)
		{
			entity = new FederationDb();
			context.Federations.Add(entity);
		}
		else
		{
			entity = await context.Federations.FindAsync(federation.Id)
				?? throw new DbException(DbErrorEnum.NotFound, $"Federation {federation.Id} was not found.");
		}

		entity.Name = federation.Name.Trim();
		try
		{
			await context.SaveChangesAsync();
		}
		catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
		{
			throw new DbException(DbErrorEnum.Duplicate, "A federation with this name already exists.", exception);
		}
		return entity.Id;
	}

	public async Task DeleteAsync(uint id)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var federation = await context.Federations.FindAsync(id)
			?? throw new DbException(DbErrorEnum.NotFound, $"Federation {id} was not found.");

		var isReferenced = await context.PlayerIdentifiers.AnyAsync(identifier => identifier.FederationId == id)
						   || await context.Tournaments.AnyAsync(tournament => tournament.NationalFederationId == id);
		if (isReferenced)
			throw new DbException(DbErrorEnum.InUse, $"Federation {id} is referenced by saved records.");

		context.Federations.Remove(federation);
		await context.SaveChangesAsync();
	}
}
