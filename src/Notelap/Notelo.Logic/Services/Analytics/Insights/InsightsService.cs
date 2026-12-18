namespace Notelo.Logic.Services.Analytics.Insights;

using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;

public class InsightsService : IInsightsService, IDisposable
{
	private readonly TelemetryConfiguration configuration;
	private readonly TelemetryClient telemetryClient;

	public InsightsService(IServiceProvider serviceProvider, string? connectionString)
	{
		configuration = new TelemetryConfiguration();
		configuration.ConnectionString = connectionString.EnsureNotNullOrEmpty();
		configuration.DisableOfflineStorage = true;
		configuration.EnableLiveMetrics = false;
		telemetryClient = new TelemetryClient(configuration);
	}

	public void TrackEvent(string name, Dictionary<string, string>? properties = null)
	{
		telemetryClient.TrackEvent(name, properties);
	}

	public void TrackPage(string pageName, Dictionary<string, string>? properties = null)
	{
		telemetryClient.TrackTrace($"Page: {pageName}", properties);
	}

	public void TrackError(Exception exception, Dictionary<string, string>? properties = null)
	{
		telemetryClient.TrackException(exception, properties);
	}

	public void Dispose()
	{
		configuration.Dispose();
	}
}