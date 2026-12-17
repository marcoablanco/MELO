namespace Notelo.App.AppConfiguration;

using Notelo.App.Features.Main;
using Notelo.App.Features.Federations.EditFederation;
using Notelo.App.Features.Federations.SearchFederation;
using Notelo.App.Features.ExtendedSplash;
using Notelo.App.Features.Dashboard;
using Notelo.App.Features.Players.EditPlayer;
using Notelo.App.Features.Players.PlayerDetail;
using Notelo.App.Features.Players.SearchPlayer;
using Notelo.App.Features.Settings;
using Notelo.App.Features.Tournaments.EditParticipation;
using Notelo.App.Features.Tournaments.EditTournament;
using Notelo.App.Features.Tournaments.ParticipationDetail;
using Notelo.App.Features.Tournaments.SearchTournament;
using Notelo.App.Features.Tournaments.TournamentDetail;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.App.Services.MainThread;
using Notelo.Logic.AppConfiguration;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

[ExcludeFromCodeCoverage]
public static class AppBootstrapper
{
	public static MauiAppBuilder RegisterDependencies(this MauiAppBuilder builder)
	{
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "notelo.db");

		builder.Services
			   .InitAppLogic(dbPath, GetAnalyticsConnectionString())
			   .RegisterFeatures()
			   .RegisterServices();

		return builder;
	}

	private static string GetAnalyticsConnectionString()
	{
		using var stream = typeof(AppBootstrapper).Assembly.GetManifestResourceStream("Notelo.App.AnalyticsSecrets.json");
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

			   // Dashboard
			   .AddTransient(s => new DashboardPage(s))
			   .AddTransient(s => new DashboardViewModel(s))

			   // Settings
			   .AddTransient(s => new SettingsPage(s))
			   .AddTransient(s => new SettingsViewModel(s))

			   // Tournaments
			   .AddTransient(s => new SearchTournamentPage(s))
			   .AddTransient(s => new SearchTournamentViewModel(s))
			   .AddTransient(s => new EditTournamentPage(s))
			   .AddTransient(s => new EditTournamentViewModel(s))
			   .AddTransient(s => new TournamentDetailPage(s))
			   .AddTransient(s => new TournamentDetailViewModel(s))
			   .AddTransient(s => new ParticipationDetailPage(s))
			   .AddTransient(s => new ParticipationDetailViewModel(s))
			   .AddTransient(s => new EditParticipationPage(s))
			   .AddTransient(s => new EditParticipationViewModel(s))

			   // Players
			   .AddTransient(s => new SearchPlayerPage(s))
			   .AddTransient(s => new SearchPlayerViewModel(s))
			   .AddTransient(s => new EditPlayerPage(s))
			   .AddTransient(s => new EditPlayerViewModel(s))
			   .AddTransient(s => new PlayerDetailPage(s))
			   .AddTransient(s => new PlayerDetailViewModel(s))

			   // Federations
			   .AddTransient(s => new SearchFederationPage(s))
			   .AddTransient(s => new SearchFederationViewModel(s))
			   .AddTransient(s => new EditFederationPage(s))
			   .AddTransient(s => new EditFederationViewModel(s));
	}

	private static IServiceCollection RegisterServices(this IServiceCollection services)
	{
		return services
			   .AddSingleton<INavigationService>(s => new NavigationService(s))
			   .AddSingleton<IMainThreadService>(s => new MainThreadService())
			   .AddSingleton<IAlertService>(s => new AlertService(s))
			   .AddSingleton(s => new RouteBuilder<SettingsPage, SettingsViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<SearchTournamentPage, SearchTournamentViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<EditTournamentPage, EditTournamentViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<TournamentDetailPage, TournamentDetailViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<ParticipationDetailPage, ParticipationDetailViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<EditParticipationPage, EditParticipationViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<EditPlayerPage, EditPlayerViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<PlayerDetailPage, PlayerDetailViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<SearchFederationPage, SearchFederationViewModel>(s))
			   .AddSingleton(s => new RouteBuilder<EditFederationPage, EditFederationViewModel>(s));
	}
}