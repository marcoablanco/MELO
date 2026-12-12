namespace Melo.App.AppConfiguration;

using Melo.App.Features.Main;
using Melo.App.Features.ExtendedSplash;
using Melo.App.Features.Profiles;
using Melo.App.Features.Dashboard;
using Melo.App.Features.Profiles.SelectActiveProfile;
using Melo.App.Features.Profiles.ProfileDetail;
using Melo.App.Features.Profiles.SelectProfileForPlayer;
using Melo.App.Features.Settings;
using Melo.App.Features.Tournaments;
using Melo.App.Features.Tournaments.PlayerTournamentDetail;
using Melo.App.Features.Tournaments.TournamentDetail;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.App.Services.MainThread;
using Melo.Logic.AppConfiguration;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static MauiAppBuilder RegisterDependencies(this MauiAppBuilder builder)
	{
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "melo.db");

		builder.Services
			   .InitAppLogic(dbPath, GetAnalyticsConnectionString())
			   .RegisterFeatures()
			   .RegisterServices();

		return builder;
	}

	private static string GetAnalyticsConnectionString()
	{
		using var stream = typeof(AppBootstrapper).Assembly.GetManifestResourceStream("Melo.App.AnalyticsSecrets.json");
		if (stream is null)
			throw new InvalidOperationException("Application Insights is not configured.");

		using var document = JsonDocument.Parse(stream);
		var connectionString = document.RootElement.GetProperty("ApplicationInsights:ConnectionString").GetString();
		return connectionString.EnsureNotNullOrEmpty();
	}

	private static IServiceCollection RegisterFeatures(this IServiceCollection services)
	{
		return services
			   .AddTransient(s => new AppShell())
			   // Extended Splash
			   .AddTransient(s => new ExtendedSplashPage(s))
			   .AddTransient(s => new ExtendedSplashViewModel(s))

			   // Profiles
			   .AddTransient(s => new ProfilePage(s))
			   .AddTransient(s => new ProfileViewModel(s))
			   .AddTransient(s => new SelectActiveProfilePage(s))
			   .AddTransient(s => new SelectActiveProfileViewModel(s))
			   .AddTransient(s => new ProfileDetailPage(s))
			   .AddTransient(s => new ProfileDetailViewModel(s))
			   .AddTransient(s => new SelectProfileForPlayerPage(s))
			   .AddTransient(s => new SelectProfileForPlayerViewModel(s))

			   // Dashboard
			   .AddTransient(s => new DashboardPage(s))
			   .AddTransient(s => new DashboardViewModel(s))

			   // Settings
			   .AddTransient(s => new SettingsPage(s))
			   .AddTransient(s => new SettingsViewModel(s))

			   // Tournaments
			   .AddTransient(s => new TournamentSearchPage(s))
			   .AddTransient(s => new TournamentSearchViewModel(s))
			   .AddTransient(s => new TournamentDetailPage(s))
			   .AddTransient(s => new TournamentDetailViewModel(s))
			   .AddTransient(s => new PlayerTournamentDetailPage(s))
			   .AddTransient(s => new PlayerTournamentDetailViewModel(s));
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services
			   .AddSingleton<INavigationService>(s => new NavigationService(s))
			   .AddSingleton<IMainThreadService>(s => new MainThreadService())
			   .AddSingleton<IAlertService>(s => new AlertService(s))
			   .AddSingleton(s => new RouteBuilder<ProfilePage, ProfileViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<ProfileDetailPage, ProfileDetailViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<SelectActiveProfilePage, SelectActiveProfileViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<SelectProfileForPlayerPage, SelectProfileForPlayerViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<SettingsPage, SettingsViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<TournamentSearchPage, TournamentSearchViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<TournamentDetailPage, TournamentDetailViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<PlayerTournamentDetailPage, PlayerTournamentDetailViewModel>(s));
	}
}