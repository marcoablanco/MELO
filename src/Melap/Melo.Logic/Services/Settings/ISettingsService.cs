namespace Melo.Logic.Services.Settings;

public interface ISettingsService
{
	Task<bool?> GetAnalyticsConsentAsync();

	Task SetAnalyticsConsentAsync(bool consent);
}
