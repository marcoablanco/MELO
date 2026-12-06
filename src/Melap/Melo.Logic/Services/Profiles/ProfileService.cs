namespace Melo.Logic.Services.Profiles;

using Melo.Logic.Services.Database.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Melo.Logic.Models;

internal class ProfileService : IProfileService
{
	private readonly IProfileRepository repository;

	public ProfileService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<IProfileRepository>();
	}

	public async Task<ProfileModel> CreateAsync(string name)
	{
		return await repository.CreateAsync(name);
	}

	public async Task<ProfileModel> GetProfileAsync(uint? profileId)
	{
		var profile = await repository.GetProfileAsync(profileId);
		profile.EnsureNotNull();

		return profile;
	}

	public async Task<List<ProfileModel>> GetAllAsync()
	{
		return await repository.GetAllAsync();
	}

	public async Task<ProfileModel?> GetActiveAsync()
	{
		return await repository.GetActiveAsync();
	}

	public Task RenameAsync(uint profileId, string name)
	{
		return repository.RenameAsync(profileId, name);
	}

	public Task SetActiveAsync(uint profileId)
	{
		return repository.SetActiveAsync(profileId);
	}

}