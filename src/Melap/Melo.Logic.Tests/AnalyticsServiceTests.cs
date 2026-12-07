namespace Melo.Logic.Tests;

using Melo.Logic.AppConfiguration;
using Melo.Logic.Services.Analytics;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

public class AnalyticsServiceTests
{
	[Fact]
	public void TrackEventAcceptsNameAndProperties()
	{
		using var serviceProvider = new ServiceCollection().BuildServiceProvider();
		var service = new AnalyticsService(serviceProvider) { UserConsent = true };
		var properties = new Dictionary<string, string> { ["screen"] = "dashboard" };

		service.TrackEvent(EventEnum.AppResume, properties);
		service.TrackEvent(EventEnum.AppSleep);

		Assert.Equal("dashboard", Assert.Single(properties).Value);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void UrlOverloadsPreserveProperties(bool consent)
	{
		using var serviceProvider = new ServiceCollection().BuildServiceProvider();
		IAnalyticsService service = new AnalyticsService(serviceProvider) { UserConsent = consent };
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
		Assert.Equal("dashboard", properties["screen"]);
	}

	[Fact]
	public void TrackEventAcceptsCallsWithoutConsent()
	{
		using var serviceProvider = new ServiceCollection().BuildServiceProvider();
		var service = new AnalyticsService(serviceProvider);

		service.TrackEvent(EventEnum.AppResume);
		service.TrackEvent(EventEnum.AppSleep, new Dictionary<string, string> { ["screen"] = "dashboard" });
		service.TrackEvent(EventEnum.PageView, "new-url", null);
		service.TrackEvent(EventEnum.AppResume, true);
		service.TrackPage("Dashboard");
	}

	[Fact]
	public void TrackErrorAcceptsThrownExceptionAndProperties()
	{
		using var serviceProvider = new ServiceCollection().BuildServiceProvider();
		var service = new AnalyticsService(serviceProvider);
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

		Assert.Equal("save", Assert.Single(properties).Value);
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
