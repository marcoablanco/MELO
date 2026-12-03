namespace Melo.App.AppConfiguration;

using Melo.App.Features.Main;
using Melo.App.Services;
using Melo.Logic.AppConfiguration;
using System.Diagnostics.CodeAnalysis;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static MauiAppBuilder RegisterDependencies(this MauiAppBuilder builder)
	{
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "melo.db");

		builder.Services
			   .InitAppLogic(dbPath)
			   .RegisterFeatures()
			   .RegisterServices();

		return builder;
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