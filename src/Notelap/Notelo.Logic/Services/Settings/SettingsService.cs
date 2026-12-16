namespace Notelo.Logic.Services.Settings;

using Notelo.Logic.Services.Database.Repositories;
using Microsoft.Extensions.DependencyInjection;

internal class SettingsService : ISettingsService
{
	private readonly ISettingsRepository repository;

	public SettingsService(IServiceProvider serviceProvider)
	{
		repository = serviceProvider.GetRequiredService<ISettingsRepository>();
	}

	public Task<bool?> GetAnalyticsConsentAsync()
	{
		return repository.GetAnalyticsConsentAsync();
	}

	public Task SetAnalyticsConsentAsync(bool consent)
	{
		return repository.SetAnalyticsConsentAsync(consent);
	}
}
