namespace Notelo.Logic.Services.Analytics;

using Notelo.Logic.Services.Analytics.Insights;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using System.Diagnostics;
using System.Text;

public partial class AnalyticsService : ReactiveObject, IAnalyticsService
{
	private static uint lineCounter = 0;
	private readonly IInsightsService insightsService;

	public AnalyticsService(IServiceProvider serviceProvider)
	{
		insightsService = serviceProvider.GetRequiredService<IInsightsService>();
		UserConsent = false;
	}

	[Reactive]
	public partial bool UserConsent { get; set; }

	public void SendEvent(EventEnum eventName, bool requireConsent = false)
	{
		if (requireConsent && !UserConsent)
			return;
		SendEvent(eventName, null);
	}

	public void SendEvent(EventEnum eventName, string url, Dictionary<string, string>? properties = null)
	{
		if (UserConsent)
		{
			properties = properties is null
				? new Dictionary<string, string>()
				: new Dictionary<string, string>(properties, properties.Comparer);
			properties["Url"] = url;
		}

		SendEvent(eventName, properties);
	}

	public void SendEvent(EventEnum eventName, Dictionary<string, string>? properties)
	{
		if (UserConsent)
		{
			insightsService.TrackEvent(eventName.ToString(), properties);
		}

		WriteLineLog(eventName.ToString(), properties);
	}


	public void TrackPage(string pageName)
	{
		if (UserConsent)
			SendEvent(EventEnum.PageView, new Dictionary<string, string> { { "PageName", pageName } });
		else
			SendEvent(EventEnum.PageView);
	}


	public void SendError(Exception exception)
	{
		SendError(exception, null);
	}

	public void SendError(Exception exception, string url, Dictionary<string, string>? properties)
	{
		if (UserConsent)
		{
			properties = properties is null
				? new Dictionary<string, string>()
				: new Dictionary<string, string>(properties, properties.Comparer);
			properties["Url"] = url;
		}

		SendError(exception, properties);
	}

	public void SendError(Exception exception, Dictionary<string, string>? properties)
	{
		if (UserConsent)
			insightsService.TrackError(exception, properties);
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