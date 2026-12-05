namespace Melo.Logic.Services.Analytics;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

public class AnalyticsService : IAnalyticsService
{
	private readonly ILogger<AnalyticsService> logger;

	public AnalyticsService(IServiceProvider serviceProvider)
	{
		logger = serviceProvider.GetRequiredService<ILogger<AnalyticsService>>();
	}

	public bool UserConsent { get; set; }

	public void TrackEvent(EventEnum eventName)
	{
		TrackEvent(eventName, null);
	}

	public void TrackEvent(EventEnum eventName, string url, Dictionary<string, string>? properties)
	{
		if (UserConsent)
		{
			properties = properties is null
				? new Dictionary<string, string>()
				: new Dictionary<string, string>(properties, properties.Comparer);
			properties["Url"] = url;
		}

		TrackEvent(eventName, properties);
	}

	public void TrackEvent(EventEnum eventName, Dictionary<string, string>? properties)
	{
		if (UserConsent)
			logger.LogInformation("Analytics event {EventName}. Properties: {Properties}",
				eventName, JsonSerializer.Serialize(properties));
		else
			logger.LogDebug("Analytics event {EventName}. Properties: {Properties}",
				eventName, JsonSerializer.Serialize(properties));
	}

	public void TrackError(Exception exception)
	{
		TrackError(exception, null);
	}

	public void TrackError(Exception exception, string url, Dictionary<string, string>? properties)
	{
		if (UserConsent)
		{
			properties = properties is null
				? new Dictionary<string, string>()
				: new Dictionary<string, string>(properties, properties.Comparer);
			properties["Url"] = url;
		}

		TrackError(exception, properties);
	}

	public void TrackError(Exception exception, Dictionary<string, string>? properties)
	{
		logger.LogError(exception, "Analytics error. Properties: {Properties}", JsonSerializer.Serialize(properties));
	}
}