namespace Notelo.Logic.Services.Federations;

using Microsoft.Extensions.DependencyInjection;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Database.Repositories;

internal class FederationsService : IFederationsService
{
	private readonly IFederationsRepository repository;

	public FederationsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IFederationsRepository>();
	}

	public Task<List<FederationModel>> GetAllAsync()
	{
		return repository.GetAllAsync();
	}
}
