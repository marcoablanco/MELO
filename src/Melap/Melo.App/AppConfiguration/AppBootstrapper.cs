namespace Melo.App.AppConfiguration;

using Melo.App.Features.Main;
using Melo.App.Services;
using Melo.Logic.AppConfiguration;
using Melo.Logic.Repositories;
using System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static MauiAppBuilder RegisterDependencies(this MauiAppBuilder builder)
	{
		builder.Services
			   .AddPlatformSettings()
			   .InitAppLogic()
			   .RegisterFeatures()
			   .RegisterServices();

		return builder;
	}

	private static IServiceCollection AddPlatformSettings(this IServiceCollection services)
	{
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "melo.db");

		return services.AddSingleton(new DatabaseSettings(dbPath));
	}

	private static IServiceCollection RegisterFeatures(this IServiceCollection services)
	{
		return services.AddSingleton<AppShell>();
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services.AddSingleton<INavigationService, NavigationService>();
	}
}