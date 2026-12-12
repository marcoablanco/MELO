namespace Melo.App.Services.Navigation;

using Melo.App.Features.Main;
using Melo.App.Features.Players.EditPlayer;
using Melo.App.Features.Players.PlayerDetail;
using Melo.App.Features.Players.SearchPlayer;
using Melo.App.Features.Settings;
using Melo.App.Features.Tournaments.EditParticipation;
using Melo.App.Features.Tournaments.EditTournament;
using Melo.App.Features.Tournaments.ParticipationDetail;
using Melo.App.Features.Tournaments.SearchTournament;
using Melo.App.Features.Tournaments.TournamentDetail;

public class NavigationService : INavigationService
{
	private readonly IServiceProvider serviceProvider;

	public NavigationService(IServiceProvider serviceProvider)
	{
		this.serviceProvider = serviceProvider;
		RegisterRoutes();
	}

	public Task GoToDashboardAsync()
	{
		return Shell.Current.GoToAsync(Routes.Dashboard);
	}

	public Task GoToSettingsAsync()
	{
		return Shell.Current.GoToAsync(Routes.Settings);
	}

	public Task GoToSearchTournamentAsync()
	{
		return Shell.Current.GoToAsync(Routes.SearchTournament);
	}

	public Task GoToEditTournamentAsync()
	{
		return Shell.Current.GoToAsync(Routes.EditTournament);
	}

	public Task GoToTournamentDetailAsync()
	{
		return Shell.Current.GoToAsync(Routes.TournamentDetail);
	}

	public Task GoToParticipationDetailAsync()
	{
		return Shell.Current.GoToAsync(Routes.ParticipationDetail);
	}

	public Task GoToEditParticipationAsync()
	{
		return Shell.Current.GoToAsync(Routes.EditParticipation);
	}

	public Task GoToPlayerDetailAsync()
	{
		return Shell.Current.GoToAsync(Routes.PlayerDetail);
	}

	public Task GoToSearchPlayerAsync()
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetContext(false);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToSearchPlayerForTournamentAsync()
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetContext(true);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToEditPlayerAsync()
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditPlayerPage, EditPlayerViewModel>>();
		route.GetPage().ViewModel.SetContext(false);
		return Shell.Current.GoToAsync(Routes.EditPlayer);
	}

	public Task GoToEditPlayerForTournamentAsync()
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditPlayerPage, EditPlayerViewModel>>();
		route.GetPage().ViewModel.SetContext(true);
		return Shell.Current.GoToAsync(Routes.EditPlayer);
	}

	public Task GoBackAsync()
	{
		return Shell.Current.GoToAsync("..");
	}


	private void RegisterRoutes()
	{
		Routing.RegisterRoute(Routes.Settings,
							  serviceProvider.GetRequiredService<RouteBuilder<SettingsPage, SettingsViewModel>>());
		Routing.RegisterRoute(Routes.SearchTournament,
							  serviceProvider.GetRequiredService<RouteBuilder<SearchTournamentPage, SearchTournamentViewModel>>());
		Routing.RegisterRoute(Routes.EditTournament,
							  serviceProvider.GetRequiredService<RouteBuilder<EditTournamentPage, EditTournamentViewModel>>());
		Routing.RegisterRoute(Routes.TournamentDetail,
							  serviceProvider.GetRequiredService<RouteBuilder<TournamentDetailPage, TournamentDetailViewModel>>());
		Routing.RegisterRoute(Routes.ParticipationDetail,
							  serviceProvider.GetRequiredService<RouteBuilder<ParticipationDetailPage, ParticipationDetailViewModel>>());
		Routing.RegisterRoute(Routes.EditParticipation,
							  serviceProvider.GetRequiredService<RouteBuilder<EditParticipationPage, EditParticipationViewModel>>());
		Routing.RegisterRoute(Routes.SearchPlayer,
							  serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>());
		Routing.RegisterRoute(Routes.EditPlayer,
							  serviceProvider.GetRequiredService<RouteBuilder<EditPlayerPage, EditPlayerViewModel>>());
		Routing.RegisterRoute(Routes.PlayerDetail,
							  serviceProvider.GetRequiredService<RouteBuilder<PlayerDetailPage, PlayerDetailViewModel>>());
	}

}