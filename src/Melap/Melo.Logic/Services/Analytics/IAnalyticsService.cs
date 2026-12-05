namespace Melo.Logic.Services.Analytics;

public interface IAnalyticsService
{
	bool UserConsent { get; set; }

	void TrackEvent(EventEnum eventName);
	void TrackEvent(EventEnum eventName, string url, Dictionary<string, string>? properties);
	void TrackEvent(EventEnum eventName, Dictionary<string, string>? properties);

	void TrackError(Exception exception);
	void TrackError(Exception exception, string url, Dictionary<string, string>? properties);
	void TrackError(Exception exception, Dictionary<string, string>? properties);
}
