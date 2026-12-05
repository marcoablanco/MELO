namespace Melo.Logic.Services.Profiles;

using Melo.Logic.Services.Database.Models;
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
		return ToModel(await repository.CreateAsync(name));
	}

	public async Task<ProfileModel> GetProfileAsync(uint? profileId)
	{
		var profile = await repository.GetProfileAsync(profileId);
		profile.EnsureNotNull();

		return ToModel(profile);
	}

	public async Task<IReadOnlyList<ProfileModel>> GetAllAsync()
	{
		var profiles = await repository.GetAllAsync();

		return profiles.Select(ToModel)
					   .ToList();
	}

	public async Task<ProfileModel?> GetActiveAsync()
	{
		var profile = await repository.GetActiveAsync();

		return profile is null ? null : ToModel(profile);
	}

	public Task RenameAsync(uint profileId, string name)
	{
		return repository.RenameAsync(profileId, name);
	}

	public Task SetActiveAsync(uint profileId)
	{
		return repository.SetActiveAsync(profileId);
	}

	private ProfileModel ToModel(ProfileDb profile)
	{
		return new ProfileModel(profile.Id, profile.Name, profile.IsActive, profile.CreatedAt);
	}
}