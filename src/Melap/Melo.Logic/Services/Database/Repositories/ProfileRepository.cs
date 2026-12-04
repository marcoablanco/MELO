namespace Melo.Logic.Services.Database.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;

internal sealed class ProfileRepository : IProfileRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public ProfileRepository(IServiceProvider services)
	{
		contextFactory = services.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<ProfileDb> CreateAsync(string name, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
		var profile = new ProfileDb(name);
		context.Profiles.Add(profile);
		await context.SaveChangesAsync(cancellationToken);
		return profile;
	}

	public async Task<IReadOnlyList<ProfileDb>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
		return await context.Profiles.AsNoTracking().OrderBy(profile => profile.Id).ToListAsync(cancellationToken);
	}

	public async Task<ProfileDb?> GetActiveAsync(CancellationToken cancellationToken = default)
	{
		await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
		return await context.Profiles.AsNoTracking().SingleOrDefaultAsync(profile => profile.IsActive, cancellationToken);
	}

	public async Task RenameAsync(uint profileId, string name, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
		var updated = await context.Profiles.Where(profile => profile.Id == profileId)
			.ExecuteUpdateAsync(update => update.SetProperty(profile => profile.Name, name), cancellationToken);
		if (updated == 0)
			throw new InvalidOperationException($"Profile {profileId} does not exist.");
	}

	public async Task SetActiveAsync(uint profileId, CancellationToken cancellationToken = default)
	{
		await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
		await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
		await context.Profiles.Where(profile => profile.IsActive)
			.ExecuteUpdateAsync(update => update.SetProperty(profile => profile.IsActive, false), cancellationToken);

		var updated = await context.Profiles.Where(profile => profile.Id == profileId)
			.ExecuteUpdateAsync(update => update.SetProperty(profile => profile.IsActive, true), cancellationToken);
		if (updated == 0)
			throw new InvalidOperationException($"Profile {profileId} does not exist.");

		await transaction.CommitAsync(cancellationToken);
	}
}
