namespace Notelo.Logic.Services.Analytics;

public interface IAnalyticsService
{
	bool UserConsent { get; set; }

	void SendEvent(EventEnum openPlayerTournament, bool requireConsent = false);
	void SendEvent(EventEnum eventName, string url, Dictionary<string, string>? properties = null);
	void SendEvent(EventEnum eventName, Dictionary<string, string>? properties);

	void TrackPage(string pageName);

	void SendError(Exception exception);
	void SendError(Exception exception, string url, Dictionary<string, string>? properties);
	void SendError(Exception exception, Dictionary<string, string>? properties);
}