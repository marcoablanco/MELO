namespace Melo.Logic.Services.Analytics;

using System.Diagnostics;
using System.Text;

public class AnalyticsService : IAnalyticsService
{
	private static uint lineCounter = 0;

	public AnalyticsService(IServiceProvider serviceProvider)
	{
	}

	public bool UserConsent { get; set; }

	public void TrackEvent(EventEnum eventName, bool requireConsent = false)
	{
		if (requireConsent && !UserConsent)
			return;
		TrackEvent(eventName, null);
	}

	public void TrackEvent(EventEnum eventName, string url, Dictionary<string, string>? properties = null)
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
		{
		}

		WriteLineLog(eventName.ToString(), properties);
	}


	public void TrackPage(string pageName)
	{
		if (UserConsent)
			TrackEvent(EventEnum.PageView, new Dictionary<string, string> { { "PageName", pageName } });
		else
			TrackEvent(EventEnum.PageView);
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
		WriteLineLog($"Exception: {GetExceptionString(exception)}", properties);
	}

	private void WriteLineLog(string message, Dictionary<string, string>? properties)
	{
		lineCounter++;
		Debug.WriteLine($"### {lineCounter:D6} ### {DateTimeOffset.Now:s} ### {message}. ### {GetPropertiesString(properties)}");
	}

	private string GetPropertiesString(Dictionary<string, string>? properties)
	{
		if (properties.IsNull())
			return string.Empty;

		StringBuilder sb = new StringBuilder();
		sb.AppendLine("Properties:");
		foreach (var kvp in properties)
			sb.AppendLine($"{kvp.Key}: {kvp.Value}.");

		return sb.ToString();
	}

	private string GetExceptionString(Exception exception, string title = "EXCEPTION")
	{
		StringBuilder sb = new StringBuilder($"--- {title} ---: {exception.Message}.");
		sb.AppendLine($"StackTrace: {exception.StackTrace}");
		if (exception.InnerException is not null)
			sb.AppendLine(GetExceptionString(exception.InnerException, "Inner Exception"));

		return sb.ToString();
	}
}