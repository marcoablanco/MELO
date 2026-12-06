namespace Melo.Logic.Services.Analytics;

public interface IAnalyticsService
{
	bool UserConsent { get; set; }

	void TrackEvent(EventEnum openPlayerTournament, bool requireConsent = false);
	void TrackEvent(EventEnum eventName, string url, Dictionary<string, string>? properties = null);
	void TrackEvent(EventEnum eventName, Dictionary<string, string>? properties);

	void TrackPage(string pageName);

	void TrackError(Exception exception);
	void TrackError(Exception exception, string url, Dictionary<string, string>? properties);
	void TrackError(Exception exception, Dictionary<string, string>? properties);
}