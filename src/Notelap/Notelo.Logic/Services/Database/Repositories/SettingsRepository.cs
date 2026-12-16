namespace Notelo.Logic.Services.Database.Repositories;

using Notelo.Logic.Services.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

internal class SettingsRepository : ISettingsRepository
{
	private readonly IDbContextFactory<ContextDb> contextFactory;

	public SettingsRepository(IServiceProvider serviceProvider)
	{
		contextFactory = serviceProvider.GetRequiredService<IDbContextFactory<ContextDb>>();
	}

	public async Task<bool?> GetAnalyticsConsentAsync()
	{
		await using var context = await contextFactory.CreateDbContextAsync();

		return await context.Settings
							.AsNoTracking()
							.Where(settings => settings.Id == 1)
							.Select(settings => (bool?)settings.AnalyticsConsent)
							.SingleOrDefaultAsync();
	}

	public async Task SetAnalyticsConsentAsync(bool consent)
	{
		await using var context = await contextFactory.CreateDbContextAsync();
		var settings = await context.Settings.FindAsync(1u);

		if (settings is null)
		{
			settings = new SettingsDb { Id = 1 };
			context.Settings.Add(settings);
		}

		settings.AnalyticsConsent = consent;
		await context.SaveChangesAsync();
	}
}
