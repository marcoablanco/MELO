namespace Melo.Logic.Tests;

using Melo.Logic.AppConfiguration;
using Melo.Logic.Services.Analytics;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class AnalyticsServiceTests
{
	[Fact]
	public void TrackEventLogsNameAndProperties()
	{
		var entries = new List<string>();
		var service = new AnalyticsService(entries.Add) { UserConsent = true };
		var properties = new Dictionary<string, string> { ["screen"] = "dashboard" };

		service.TrackEvent(EventEnum.AppResume, properties);
		service.TrackEvent(EventEnum.AppSleep);

		Assert.Equal(2, entries.Count);
		Assert.Contains("Analytics event AppResume.", entries[0]);
		Assert.Contains("screen: dashboard", entries[0]);
		Assert.Contains("Analytics event AppSleep.", entries[1]);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void UrlOverloadsPreservePropertiesAndRespectConsent(bool consent)
	{
		var entries = new List<string>();
		IAnalyticsService service = new AnalyticsService(entries.Add) { UserConsent = consent };
		var properties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["url"] = "original",
			["screen"] = "dashboard"
		};
		var exception = new InvalidOperationException("Example error");

		service.TrackEvent(EventEnum.AppResume, "new-url", properties);
		service.TrackError(exception, "new-url", properties);
		service.TrackEvent(EventEnum.AppSleep, "new-url", null);
		service.TrackError(exception, "new-url", null);

		Assert.Equal(2, properties.Count);
		Assert.Equal("original", properties["url"]);
		Assert.Equal(4, entries.Count);
		Assert.Contains("screen: dashboard", entries[0]);
		Assert.Contains("screen: dashboard", entries[1]);
		Assert.Contains("Example error", entries[1]);
		Assert.Contains("Example error", entries[3]);
		foreach (var entry in entries)
		{
			if (consent)
				Assert.Contains("new-url", entry);
			else
				Assert.DoesNotContain("new-url", entry);
		}
	}

	[Fact]
	public void TrackEventLogsWithoutConsent()
	{
		var entries = new List<string>();
		var service = new AnalyticsService(entries.Add);

		service.TrackEvent(EventEnum.AppResume);
		service.TrackEvent(EventEnum.AppSleep, new Dictionary<string, string> { ["screen"] = "dashboard" });
		service.TrackEvent(EventEnum.PageView, "new-url", null);

		Assert.Equal(3, entries.Count);
		Assert.Contains("Analytics event AppResume.", entries[0]);
		Assert.Contains("screen: dashboard", entries[1]);
		Assert.DoesNotContain("new-url", entries[2]);
	}

	[Fact]
	public void TrackErrorLogsExceptionAndProperties()
	{
		var entries = new List<string>();
		var service = new AnalyticsService(entries.Add);
		Exception exception;
		try
		{
			throw new InvalidOperationException("Example error", new ArgumentException("Inner error"));
		}
		catch (Exception caught)
		{
			exception = caught;
		}
		var properties = new Dictionary<string, string> { ["operation"] = "save" };

		service.TrackError(exception, properties);
		service.TrackError(exception);

		Assert.Equal(2, entries.Count);
		Assert.All(entries, entry =>
		{
			Assert.Contains("Example error", entry);
			Assert.Contains("Inner error", entry);
			Assert.Contains(exception.StackTrace!, entry);
		});
		Assert.Contains("operation: save", entries[0]);
	}

	[Fact]
	public void InitAppLogicRegistersAnalyticsService()
	{
		using var serviceProvider = new ServiceCollection()
			.AddLogging()
			.InitAppLogic("analytics-test.db")
			.BuildServiceProvider();

		Assert.IsType<AnalyticsService>(serviceProvider.GetRequiredService<IAnalyticsService>());
	}
}
