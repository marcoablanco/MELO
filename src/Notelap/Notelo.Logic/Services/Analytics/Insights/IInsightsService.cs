namespace Notelo.Logic.Services.Analytics.Insights;

public interface IInsightsService
{
	void TrackEvent(string name, Dictionary<string, string>? properties = null);
	void TrackError(Exception exception, Dictionary<string, string>? properties = null);
}