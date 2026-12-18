namespace Notelo.App.Services.Navigation;

using Notelo.App.Features.Main;
using Notelo.App.Features.Players.EditPlayer;
using Notelo.App.Features.Players.PlayerDetail;
using Notelo.App.Features.Players.SearchPlayer;
using Notelo.App.Features.Settings;
using Notelo.App.Features.Tournaments.EditParticipation;
using Notelo.App.Features.Tournaments.EditTournament;
using Notelo.App.Features.Tournaments.ParticipationDetail;
using Notelo.App.Features.Tournaments.Rounds;
using Notelo.App.Features.Tournaments.Games;
using Notelo.App.Features.Tournaments.SearchTournament;
using Notelo.App.Features.Tournaments.TournamentDetail;
using Notelo.Logic.Models;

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

	public async Task GoToEditTournamentAsync(TournamentModel tournament)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditTournamentPage, EditTournamentViewModel>>();
		if (!await route.GetPage().ViewModel.LoadNationalFederationsAsync())
			return;
		route.GetPage().ViewModel.SetData(tournament);
		await Shell.Current.GoToAsync(Routes.EditTournament);
	}

	public async Task GoToCreateTournamentAsync()
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditTournamentPage, EditTournamentViewModel>>();
		if (!await route.GetPage().ViewModel.LoadNationalFederationsAsync())
			return;
		route.GetPage().ViewModel.SetData(null);
		await Shell.Current.GoToAsync(Routes.EditTournament);
	}

	public Task GoToTournamentDetailAsync(uint tournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<TournamentDetailPage, TournamentDetailViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId);
		return Shell.Current.GoToAsync(Routes.TournamentDetail);
	}

	public Task GoToRoundsAsync(uint tournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<RoundsPage, RoundsViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId);
		return Shell.Current.GoToAsync(Routes.Rounds);
	}

	public Task GoToGamesAsync(uint tournamentId, uint roundId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<GamesPage, GamesViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId, roundId);
		return Shell.Current.GoToAsync(Routes.Games);
	}

	public Task GoToPersonalGamesAsync(uint tournamentId, uint roundId, uint participationId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<GamesPage, GamesViewModel>>();
		route.GetPage().ViewModel.SetDataForPersonalResult(tournamentId, roundId, participationId);
		return Shell.Current.GoToAsync(Routes.Games);
	}

	public Task GoToAddPersonalGameAsync(uint tournamentId, uint participationId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<GamesPage, GamesViewModel>>();
		route.GetPage().ViewModel.SetDataForNewPersonalGame(tournamentId, participationId);
		return Shell.Current.GoToAsync(Routes.Games);
	}

	public Task GoToAddPersonalSoloAsync(uint tournamentId, uint participationId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<GamesPage, GamesViewModel>>();
		route.GetPage().ViewModel.SetDataForNewPersonalSolo(tournamentId, participationId);
		return Shell.Current.GoToAsync(Routes.Games);
	}

	public Task GoToSearchPlayerForGameAsync(uint tournamentId, Action<uint> onSelected)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetDataForGame(tournamentId, onSelected);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToCreatePlayerForGameAsync(uint tournamentId, Action<uint> onSelected, bool fromSearch)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditPlayerPage, EditPlayerViewModel>>();
		route.GetPage().ViewModel.SetDataForGame(tournamentId, onSelected, fromSearch);
		return Shell.Current.GoToAsync(Routes.EditPlayer);
	}

	public Task GoToCreateParticipationForGameAsync(uint tournamentId, uint playerId, Action<uint> onSelected,
		bool returnThroughSearch)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditParticipationPage, EditParticipationViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId, null, playerId, true, returnThroughSearch, onSelected);
		return Shell.Current.GoToAsync(Routes.EditParticipation);
	}

	public Task GoToParticipationDetailAsync(uint tournamentId, uint participationId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<ParticipationDetailPage, ParticipationDetailViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId, participationId);
		return Shell.Current.GoToAsync(Routes.ParticipationDetail);
	}

	public Task GoToEditParticipationAsync(uint tournamentId, uint? participationId, uint? playerId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditParticipationPage, EditParticipationViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId, participationId, playerId);
		return Shell.Current.GoToAsync(Routes.EditParticipation);
	}

	public Task GoToCreateOpponentAsync(uint tournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditParticipationPage, EditParticipationViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId, null, null, true);
		return Shell.Current.GoToAsync(Routes.EditParticipation);
	}

	public Task GoToCreateOpponentFromPlayerAsync(uint tournamentId, uint playerId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditParticipationPage, EditParticipationViewModel>>();
		route.GetPage().ViewModel.SetData(tournamentId, null, playerId, true, true);
		return Shell.Current.GoToAsync(Routes.EditParticipation);
	}

	public Task GoToPlayerDetailAsync(uint playerId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<PlayerDetailPage, PlayerDetailViewModel>>();
		route.GetPage().ViewModel.SetData(playerId);
		return Shell.Current.GoToAsync(Routes.PlayerDetail);
	}

	public Task GoToSearchPlayerAsync()
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetData(false, null);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToSearchPlayerForTournamentAsync(uint tournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetData(true, tournamentId);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToSearchPlayerForPersonalGameAsync(uint tournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetData(true, tournamentId, null, true);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToSearchPlayerForParticipationAsync(uint tournamentId, uint participationId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<SearchPlayerPage, SearchPlayerViewModel>>();
		route.GetPage().ViewModel.SetData(true, tournamentId, participationId);
		return Shell.Current.GoToAsync(Routes.SearchPlayer);
	}

	public Task GoToEditPlayerAsync(uint? playerId, bool isForTournament, uint? tournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditPlayerPage, EditPlayerViewModel>>();
		route.GetPage().ViewModel.SetData(playerId, isForTournament, tournamentId);
		return Shell.Current.GoToAsync(Routes.EditPlayer);
	}

	public Task GoToCreatePlayerForPersonalGameAsync(uint tournamentId, string name, uint? federationId, string identifier)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<EditPlayerPage, EditPlayerViewModel>>();
		route.GetPage().ViewModel.SetDataForPersonalGame(tournamentId, name, federationId, identifier);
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
		Routing.RegisterRoute(Routes.Rounds,
			serviceProvider.GetRequiredService<RouteBuilder<RoundsPage, RoundsViewModel>>());
		Routing.RegisterRoute(Routes.Games,
			serviceProvider.GetRequiredService<RouteBuilder<GamesPage, GamesViewModel>>());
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