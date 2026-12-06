namespace Melo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Melo.Logic.Services.Database.Models;
using Melo.Logic.Models;

internal class ProfileRepository : IProfileRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public ProfileRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<ProfileModel> CreateAsync(string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);

		await using var context = await contextFactory.CreateDbContextAsync();
		var profile = new ProfileDb(name);
		context.Profiles.Add(profile);
		await context.SaveChangesAsync();

		return ToModel(profile);
	}

	public async Task<ProfileModel?> GetProfileAsync(uint? profileId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		var profile = await context.Profiles
							.AsNoTracking()
							.FirstOrDefaultAsync(p => p.Id == profileId);
		return profile is null ? null : ToModel(profile);
	}

	public async Task<List<ProfileModel>> GetAllAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		var profiles = await context.Profiles
							.AsNoTracking()
							.OrderBy(profile => profile.Id)
							.ToListAsync();
		return profiles.Select(ToModel).ToList();
	}

	public async Task<ProfileModel?> GetActiveAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		var profile = await context.Profiles
							.AsNoTracking()
							.SingleOrDefaultAsync(profile => profile.IsActive);
		return profile is null ? null : ToModel(profile);
	}

	public async Task RenameAsync(uint profileId, string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);

		await using var context = await contextFactory.CreateDbContextAsync();
		var updated = await context.Profiles
								   .Where(profile => profile.Id == profileId)
								   .ExecuteUpdateAsync(update => update.SetProperty(profile => profile.Name, name));

		if (updated == 0)
			throw new InvalidOperationException($"Profile {profileId} does not exist.");
	}

	public async Task SetActiveAsync(uint profileId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		await using var transaction = await context.Database.BeginTransactionAsync();

		await context.Profiles
					 .Where(profile => profile.IsActive)
					 .ExecuteUpdateAsync(update => update.SetProperty(profile => profile.IsActive, false));

		var updated = await context.Profiles
								   .Where(profile => profile.Id == profileId)
								   .ExecuteUpdateAsync(update => update.SetProperty(profile => profile.IsActive, true));

		if (updated == 0)
			throw new InvalidOperationException($"Profile {profileId} does not exist.");

		await transaction.CommitAsync();
	}

	private static ProfileModel ToModel(ProfileDb profile)
	{
		return new ProfileModel(profile.Id, profile.Name, profile.IsActive, profile.CreatedAt);
	}
}