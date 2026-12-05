namespace Melo.Logic.Tests;

using Melo.Logic.AppConfiguration;
using Melo.Logic.Services.Analytics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

public class AnalyticsServiceTests
{
	[Fact]
	public void TrackEventLogsNameAndProperties()
	{
		var logger = new RecordingLogger();
		using var serviceProvider = new ServiceCollection()
			.AddSingleton<ILogger<AnalyticsService>>(logger)
			.BuildServiceProvider();
		var service = new AnalyticsService(serviceProvider) { UserConsent = true };
		var properties = new Dictionary<string, string> { ["screen"] = "dashboard" };

		service.TrackEvent((EventEnum)1, properties);
		service.TrackEvent((EventEnum)2);

		Assert.Equal(2, logger.Entries.Count);
		Assert.Equal(LogLevel.Information, logger.Entries[0].Level);
		Assert.Contains("1", logger.Entries[0].Message);
		Assert.Contains("\"screen\":\"dashboard\"", logger.Entries[0].Message);
		Assert.Equal(LogLevel.Information, logger.Entries[1].Level);
		Assert.Contains("2", logger.Entries[1].Message);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void UrlOverloadsPreservePropertiesAndRespectConsent(bool consent)
	{
		var logger = new RecordingLogger();
		using var serviceProvider = new ServiceCollection()
			.AddSingleton<ILogger<AnalyticsService>>(logger)
			.BuildServiceProvider();
		IAnalyticsService service = new AnalyticsService(serviceProvider);
		service.UserConsent = consent;
		var properties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["url"] = "original",
			["screen"] = "dashboard"
		};
		var exception = new InvalidOperationException("Example error");

		service.TrackEvent((EventEnum)1, "new-url", properties);
		service.TrackError(exception, "new-url", properties);
		service.TrackEvent((EventEnum)2, "new-url", null);
		service.TrackError(exception, "new-url", null);

		Assert.Equal(2, properties.Count);
		Assert.Equal("original", properties["url"]);
		Assert.Equal(4, logger.Entries.Count);
		Assert.Equal(consent ? LogLevel.Information : LogLevel.Debug, logger.Entries[0].Level);
		Assert.Equal(LogLevel.Error, logger.Entries[1].Level);
		Assert.Equal(consent ? LogLevel.Information : LogLevel.Debug, logger.Entries[2].Level);
		Assert.Equal(LogLevel.Error, logger.Entries[3].Level);

		foreach (var entry in logger.Entries)
		{
			if (consent)
				Assert.Contains("new-url", entry.Message);
			else
				Assert.DoesNotContain("new-url", entry.Message);
		}
	}

	[Fact]
	public void TrackEventLogsDebugWithoutConsent()
	{
		var logger = new RecordingLogger();
		using var serviceProvider = new ServiceCollection()
			.AddSingleton<ILogger<AnalyticsService>>(logger)
			.BuildServiceProvider();
		var service = new AnalyticsService(serviceProvider);

		service.TrackEvent((EventEnum)1);
		service.TrackEvent((EventEnum)2, new Dictionary<string, string> { ["screen"] = "dashboard" });
		service.TrackEvent((EventEnum)3, "url", null);

		Assert.Equal(3, logger.Entries.Count);
		Assert.All(logger.Entries, entry => Assert.Equal(LogLevel.Debug, entry.Level));
		Assert.Contains("1", logger.Entries[0].Message);
		Assert.Contains("\"screen\":\"dashboard\"", logger.Entries[1].Message);
		Assert.DoesNotContain("url", logger.Entries[2].Message);
	}

	[Fact]
	public void TrackErrorLogsExceptionAndProperties()
	{
		var logger = new RecordingLogger();
		using var serviceProvider = new ServiceCollection()
			.AddSingleton<ILogger<AnalyticsService>>(logger)
			.BuildServiceProvider();
		var service = new AnalyticsService(serviceProvider);
		var exception = new InvalidOperationException("Example error");
		var properties = new Dictionary<string, string> { ["operation"] = "save" };

		service.TrackError(exception, properties);
		service.TrackError(exception);

		Assert.Equal(2, logger.Entries.Count);
		Assert.All(logger.Entries, entry =>
		{
			Assert.Equal(LogLevel.Error, entry.Level);
			Assert.Same(exception, entry.Exception);
		});
		Assert.Contains("\"operation\":\"save\"", logger.Entries[0].Message);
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

	private class RecordingLogger : ILogger<AnalyticsService>
	{
		public RecordingLogger()
		{
			Entries = new List<(LogLevel Level, string Message, Exception? Exception)>();
		}

		public List<(LogLevel Level, string Message, Exception? Exception)> Entries { get; }

		public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

		public bool IsEnabled(LogLevel logLevel) => true;

		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
								Func<TState, Exception?, string> formatter)
		{
			Entries.Add((logLevel, formatter(state, exception), exception));
		}
	}
}
