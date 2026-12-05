namespace Melo.App.Services.Navigation;

using Melo.App.Features.Main;
using Melo.App.Features.Profiles;
using Melo.App.Features.Dashboard;
using Melo.App.Features.Profiles.SelectActiveProfile;
using Melo.App.Features.Profiles.ProfileDetail;
using Melo.App.Features.Profiles.SelectProfileForPlayer;
using Melo.App.Features.Settings;
using Melo.App.Features.Tournaments;
using Melo.App.Features.Tournaments.PlayerTournamentDetail;
using Melo.App.Features.Tournaments.TournamentDetail;
using Melo.Logic.Models;

public class NavigationService : INavigationService
{
	private readonly IServiceProvider serviceProvider;

	public NavigationService(IServiceProvider serviceProvider)
	{
		this.serviceProvider = serviceProvider;
		RegisterRoutes(serviceProvider);
	}

	public Task GoToCreateProfileAsync()
	{
		return Shell.Current.GoToAsync(Routes.Profile);
	}

	public Task GoToDashboardAsync()
	{
		return Shell.Current.GoToAsync(Routes.Dashboard);
	}

	public Task GoToSelectActiveProfileAsync()
	{
		return Shell.Current.GoToAsync(Routes.SelectActiveProfile);
	}

	public Task GoToProfilesAsync()
	{
		return Shell.Current.GoToAsync(Routes.ManageProfiles);
	}

	public async Task GoToProfileDetailAsync(uint? profileId = null)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<ProfileDetailPage, ProfileDetailViewModel>>();
		var page = route.GetPage();
		var viewModel = page.ViewModel;
		viewModel.SetData(profileId);

		await Shell.Current.GoToAsync(Routes.ProfileDetail);
	}

	public Task GoToSettingsAsync()
	{
		return Shell.Current.GoToAsync(Routes.Settings);
	}

	public Task GoToTournamentSearchAsync()
	{
		return Shell.Current.GoToAsync(Routes.TournamentSearch);
	}

	public Task GoToTournamentDetailAsync()
	{
		return Shell.Current.GoToAsync(Routes.TournamentDetail);
	}

	public async Task GoToTournamentDetailAsync(TournamentDetailsModel tournament)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<TournamentDetailPage, TournamentDetailViewModel>>();
		route.GetPage().ViewModel.SetData(tournament);

		await Shell.Current.GoToAsync(Routes.TournamentDetail);
	}

	public async Task GoToPlayerTournamentDetailAsync(uint? playerTournamentId = null)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<PlayerTournamentDetailPage, PlayerTournamentDetailViewModel>>();
		var page = route.GetPage();
		var viewModel = page.ViewModel;
		viewModel.SetData(playerTournamentId);

		await Shell.Current.GoToAsync(Routes.PlayerTournamentDetail);
	}

	public async Task GoToPlayerTournamentDetailAsync(PlayerTournamentModel playerTournament)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<PlayerTournamentDetailPage, PlayerTournamentDetailViewModel>>();
		route.GetPage().ViewModel.SetData(playerTournament);

		await Shell.Current.GoToAsync(Routes.PlayerTournamentDetail);
	}

	public async Task GoToCachedPlayerTournamentDetailAsync(uint cachedPlayerTournamentId)
	{
		var route = serviceProvider.GetRequiredService<RouteBuilder<PlayerTournamentDetailPage, PlayerTournamentDetailViewModel>>();
		route.GetPage().ViewModel.SetCachedData(cachedPlayerTournamentId);
		await Shell.Current.GoToAsync(Routes.PlayerTournamentDetail);
	}

	public Task GoToSelectProfileForPlayerAsync()
	{
		return Shell.Current.GoToAsync(Routes.SelectProfileForPlayer);
	}

	public Task GoBackAsync()
	{
		return Shell.Current.GoToAsync("..");
	}


	private void RegisterRoutes(IServiceProvider serviceProvider)
	{
		Routing.RegisterRoute(Routes.ManageProfiles, serviceProvider.GetRequiredService<RouteBuilder<ProfilePage, ProfileViewModel>>());
		Routing.RegisterRoute(Routes.ProfileDetail, serviceProvider.GetRequiredService<RouteBuilder<ProfileDetailPage, ProfileDetailViewModel>>());
		Routing.RegisterRoute(Routes.SelectActiveProfile, serviceProvider.GetRequiredService<RouteBuilder<SelectActiveProfilePage, SelectActiveProfileViewModel>>());
		Routing.RegisterRoute(Routes.SelectProfileForPlayer, serviceProvider.GetRequiredService<RouteBuilder<SelectProfileForPlayerPage, SelectProfileForPlayerViewModel>>());
		Routing.RegisterRoute(Routes.Settings, serviceProvider.GetRequiredService<RouteBuilder<SettingsPage, SettingsViewModel>>());
		Routing.RegisterRoute(Routes.TournamentSearch, serviceProvider.GetRequiredService<RouteBuilder<TournamentSearchPage, TournamentSearchViewModel>>());
		Routing.RegisterRoute(Routes.TournamentDetail, serviceProvider.GetRequiredService<RouteBuilder<TournamentDetailPage, TournamentDetailViewModel>>());
		Routing.RegisterRoute(Routes.PlayerTournamentDetail, serviceProvider.GetRequiredService<RouteBuilder<PlayerTournamentDetailPage, PlayerTournamentDetailViewModel>>());
	}
}