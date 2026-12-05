namespace Melo.App.AppConfiguration;

using Melo.App.Features.Main;
using Melo.App.Features.ExtendedSplash;
using Melo.App.Features.Profiles;
using Melo.App.Features.Dashboard;
using Melo.App.Features.Profiles.SelectActiveProfile;
using Melo.App.Features.Profiles.ProfileDetail;
using Melo.App.Features.Profiles.SelectProfileForPlayer;
using Melo.App.Features.Settings;
using Melo.App.Features.Tournaments.PlayerTournamentDetail;
using Melo.App.Features.Tournaments.TournamentDetail;
using Melo.App.Features.Tournaments.TournamentSearch;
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
			.AddTransient<ProfileDetailPage>()
			.AddTransient<ProfileDetailViewModel>()
			.AddTransient<SelectProfileForPlayerPage>()
			.AddTransient<SelectProfileForPlayerViewModel>()

			// Dashboard
			.AddTransient<DashboardPage>()
			.AddTransient<DashboardViewModel>()

			// Settings
			.AddTransient<SettingsPage>()
			.AddTransient<SettingsViewModel>()

			// Tournaments
			.AddTransient<TournamentSearchPage>()
			.AddTransient<TournamentSearchViewModel>()
			.AddTransient<TournamentDetailPage>()
			.AddTransient<TournamentDetailViewModel>()
			.AddTransient<PlayerTournamentDetailPage>()
			.AddTransient<PlayerTournamentDetailViewModel>();
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services
			.AddSingleton<INavigationService, NavigationService>()
			.AddSingleton<IMainThreadService, MainThreadService>()
			.AddSingleton<IAlertService, AlertService>()
			.AddSingleton(typeof(RouteBuilder<,>));
	}
}