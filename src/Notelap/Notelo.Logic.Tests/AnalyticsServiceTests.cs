namespace Notelo.Logic.Tests;

using Notelo.Logic.AppConfiguration;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Analytics.Insights;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

public class AnalyticsServiceTests
{

	[Fact]
	public void ErrorsAreSentOnlyWithConsent()
	{
		var insightsService = Substitute.For<IInsightsService>();
		using var provider = CreateProvider(insightsService);
		var service = new AnalyticsService(provider);
		var exception = new InvalidOperationException("test");

		service.SendError(exception);
		service.SendError(exception, new Dictionary<string, string> { ["Context"] = "test" });
		service.SendError(exception, "https://example.test", null);
		insightsService.DidNotReceive().TrackError(Arg.Any<Exception>(), Arg.Any<Dictionary<string, string>?>());

		service.UserConsent = true;
		service.SendError(exception);
		insightsService.Received(1).TrackError(exception, null);

		var properties = new Dictionary<string, string> { ["Context"] = "test" };
		service.SendError(exception, "https://example.test", properties);
		insightsService.Received(1).TrackError(exception,
			Arg.Is<Dictionary<string, string>?>(p => p != null && p["Url"] == "https://example.test" && p["Context"] == "test"));
		Assert.False(properties.ContainsKey("Url"));

		service.UserConsent = false;
		service.SendError(exception);
		insightsService.Received(2).TrackError(Arg.Any<Exception>(), Arg.Any<Dictionary<string, string>?>());
	}

	[Fact]
	public void InitAppLogicRegistersAnalyticsService()
	{
		using var provider = new ServiceCollection()
			.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>))
			.InitAppLogic("analytics-test.db", "InstrumentationKey=00000000-0000-0000-0000-000000000001")
			.BuildServiceProvider();

		Assert.IsType<AnalyticsService>(provider.GetRequiredService<IAnalyticsService>());
	}

	private ServiceProvider CreateProvider(IInsightsService insightsService)
	{
		return new ServiceCollection()
			.AddSingleton(insightsService)
			.BuildServiceProvider();
	}
}
