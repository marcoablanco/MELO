namespace Melo.Logic.Services.Profiles;

using Database.Models;
using Database.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Models;

internal sealed class ProfileService : IProfileService
{
	private readonly IProfileRepository repository;

	public ProfileService(IServiceProvider services)
	{
		repository = services.GetRequiredService<IProfileRepository>();
	}

	public async Task<ProfileModel> CreateAsync(string name, CancellationToken cancellationToken = default)
	{
		return ToModel(await repository.CreateAsync(name, cancellationToken));
	}

	public async Task<IReadOnlyList<ProfileModel>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var profiles = await repository.GetAllAsync(cancellationToken);
		return profiles.Select(ToModel).ToList();
	}

	public async Task<ProfileModel?> GetActiveAsync(CancellationToken cancellationToken = default)
	{
		var profile = await repository.GetActiveAsync(cancellationToken);
		return profile is null ? null : ToModel(profile);
	}

	public Task RenameAsync(uint profileId, string name, CancellationToken cancellationToken = default)
	{
		return repository.RenameAsync(profileId, name, cancellationToken);
	}

	public Task SetActiveAsync(uint profileId, CancellationToken cancellationToken = default)
	{
		return repository.SetActiveAsync(profileId, cancellationToken);
	}

	private ProfileModel ToModel(ProfileDb profile)
	{
		return new ProfileModel(profile.Id, profile.Name, profile.IsActive, profile.CreatedAt);
	}
}
