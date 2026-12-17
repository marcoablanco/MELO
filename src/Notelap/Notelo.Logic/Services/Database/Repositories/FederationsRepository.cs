namespace Notelo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;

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
}
