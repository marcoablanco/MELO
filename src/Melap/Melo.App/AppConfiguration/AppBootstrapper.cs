namespace Melo.App.AppConfiguration;

using Melo.App.Features.Main;
using Melo.App.Features.ExtendedSplash;
using Melo.App.Features.Profiles;
using Melo.App.Features.Dashboard;
using Melo.App.Features.Profiles.SelectActiveProfile;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.App.Services.MainThread;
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
		return services
			.AddSingleton<AppShell>()
			// Extended Splash
			.AddTransient<ExtendedSplashPage>()
			.AddTransient<ExtendedSplashViewModel>()

			// Profiles
			.AddTransient<ProfilePage>()
			.AddTransient<ProfileViewModel>()
			.AddTransient<SelectActiveProfilePage>()
			.AddTransient<SelectActiveProfileViewModel>()

			// Dashboard
			.AddTransient<DashboardPage>()
			.AddTransient<DashboardViewModel>();
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services
			.AddSingleton<INavigationService, NavigationService>()
			.AddSingleton<IMainThreadService, MainThreadService>()
			.AddSingleton<IAlertService, AlertService>();
	}
}