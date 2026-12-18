namespace Notelo.Logic.Tests;

using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Analytics.Insights;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;

public class InsightsServiceTests
{
	[Fact]
	public async Task ConfiguredSdkExportsErrorsToTheConfiguredEndpoint()
	{
		using var socket = new TcpListener(IPAddress.Loopback, 0);
		socket.Start();
		var port = ((IPEndPoint)socket.LocalEndpoint).Port;
		socket.Stop();
		var endpoint = $"http://127.0.0.1:{port}/";
		using var listener = new HttpListener();
		listener.Prefixes.Add(endpoint);
		listener.Start();
		using var provider = new ServiceCollection()
			.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>))
			.BuildServiceProvider();
		var service = new InsightsService(provider, $"InstrumentationKey={Guid.NewGuid()};IngestionEndpoint={endpoint}");
		service.TrackError(new InvalidOperationException("test error"));

		var shutdown = Task.Run(service.Dispose);
		var context = await listener.GetContextAsync().WaitAsync(TimeSpan.FromSeconds(20));
		using var reader = new StreamReader(context.Request.InputStream);
		var body = await reader.ReadToEndAsync();
		var response = Encoding.UTF8.GetBytes("{\"itemsReceived\":1,\"itemsAccepted\":1,\"errors\":[]}");
		context.Response.StatusCode = 200;
		await context.Response.OutputStream.WriteAsync(response);
		context.Response.Close();
		await shutdown.WaitAsync(TimeSpan.FromSeconds(20));

		Assert.Contains("test error", body);
	}

	[Fact]
	public async Task ConfiguredSdkExportsEventsToTheConfiguredEndpoint()
	{
		using var socket = new TcpListener(IPAddress.Loopback, 0);
		socket.Start();
		var port = ((IPEndPoint)socket.LocalEndpoint).Port;
		socket.Stop();
		var endpoint = $"http://127.0.0.1:{port}/";
		using var listener = new HttpListener();
		listener.Prefixes.Add(endpoint);
		listener.Start();
		using var provider = new ServiceCollection()
			.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>))
			.BuildServiceProvider();
		var service = new InsightsService(provider, $"InstrumentationKey={Guid.NewGuid()};IngestionEndpoint={endpoint};LiveEndpoint={endpoint}");
		service.TrackEvent(nameof(EventEnum.AppResume), new Dictionary<string, string> { ["Example"] = "value" });

		var shutdown = Task.Run(service.Dispose);
		string body;
		do
		{
			var context = await listener.GetContextAsync().WaitAsync(TimeSpan.FromSeconds(20));
			using var reader = new StreamReader(context.Request.InputStream);
			body = await reader.ReadToEndAsync();
			var response = Encoding.UTF8.GetBytes("{\"itemsReceived\":1,\"itemsAccepted\":1,\"errors\":[]}");
			context.Response.StatusCode = 200;
			await context.Response.OutputStream.WriteAsync(response);
			context.Response.Close();
		} while (!body.Contains(nameof(EventEnum.AppResume)));
		await shutdown.WaitAsync(TimeSpan.FromSeconds(20));

		Assert.Contains(nameof(EventEnum.AppResume), body);
		Assert.Contains("Example", body);
		Assert.Contains("value", body);
	}
}
