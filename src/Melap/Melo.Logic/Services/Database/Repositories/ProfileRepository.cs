namespace Melo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Melo.Logic.Services.Database.Models;

internal class ProfileRepository : IProfileRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public ProfileRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<ProfileDb> CreateAsync(string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);

		await using var context = await contextFactory.CreateDbContextAsync();
		var profile = new ProfileDb(name);
		context.Profiles.Add(profile);
		await context.SaveChangesAsync();

		return profile;
	}

	public async Task<ProfileDb?> GetProfileAsync(uint? profileId)
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		return await context.Profiles
							.AsNoTracking()
							.FirstOrDefaultAsync(p => p.Id == profileId);
	}

	public async Task<IReadOnlyList<ProfileDb>> GetAllAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		return await context.Profiles
							.AsNoTracking()
							.OrderBy(profile => profile.Id)
							.ToListAsync();
	}

	public async Task<ProfileDb?> GetActiveAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		return await context.Profiles
							.AsNoTracking()
							.SingleOrDefaultAsync(profile => profile.IsActive);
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
}