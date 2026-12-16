namespace Notelo.Logic.Services.Database.Repositories;

internal interface ISettingsRepository
{
	Task<bool?> GetAnalyticsConsentAsync();

	Task SetAnalyticsConsentAsync(bool consent);
}
