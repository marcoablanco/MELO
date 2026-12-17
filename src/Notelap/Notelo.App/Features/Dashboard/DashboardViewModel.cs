namespace Notelo.App.Features.Dashboard;

using Notelo.App.Bases;
using Notelo.App.Features.Dashboard.Strings;
using Notelo.App.Models;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class DashboardViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private readonly ITournamentsService tournamentsService;
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		Tournaments = new List<ResumeTournamentUIModel>();
		FavoritePlayers = new List<Notelo.Logic.Models.PlayerModel>();
		FavoritePlayerNames = new List<string>();
		SelectedFavoriteIndex = -1;
		CreateTournamentCommand = CreateCommand(navigationService.GoToCreateTournamentAsync);
		SearchTournamentCommand = CreateCommand(navigationService.GoToSearchTournamentAsync);
		SettingsCommand = CreateCommand(navigationService.GoToSettingsAsync);
		SearchPlayerCommand = CreateCommand(navigationService.GoToSearchPlayerAsync);
		CreatePlayerCommand = CreateCommand(() => navigationService.GoToEditPlayerAsync(null, false, null));
		OpenFavoriteCommand = CreateCommand(OpenFavoriteAsync);
		OpenTournamentCommand = CreateCommand<uint>(OpenTournamentAsync);
	}

	[Reactive]
	public partial List<ResumeTournamentUIModel> Tournaments { get; private set; }

	[Reactive]
	public partial List<Notelo.Logic.Models.PlayerModel> FavoritePlayers { get; private set; }

	[Reactive]
	public partial List<string> FavoritePlayerNames { get; private set; }

	[Reactive]
	public partial int SelectedFavoriteIndex { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> CreateTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CreatePlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenFavoriteCommand { get; }
	public ReactiveCommand<uint, RxVoid> OpenTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchTournamentCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SettingsCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadTournamentsAsync();
		await LoadFavoritePlayersAsync();
	}

	private async Task LoadTournamentsAsync()
	{
		try
		{
			var tournaments = await tournamentsService.GetResumesAsync();
			Tournaments = tournaments.Select(tournament => ResumeTournamentUIModel.From(tournament, OpenTournamentCommand))
									 .ToList();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task OpenTournamentAsync(uint id)
	{
		try
		{
			await navigationService.GoToTournamentDetailAsync(id);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}

	private async Task LoadFavoritePlayersAsync()
	{
		try
		{
			FavoritePlayers = (await playersService.SearchAsync(null))
				.Where(player => player.IsFavorite)
				.ToList();
			FavoritePlayerNames = FavoritePlayers.Select(player => player.Name).ToList();
			SelectedFavoriteIndex = -1;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			FavoritePlayers = new List<Notelo.Logic.Models.PlayerModel>();
			FavoritePlayerNames = new List<string>();
			SelectedFavoriteIndex = -1;
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task OpenFavoriteAsync()
	{
		if (SelectedFavoriteIndex < 0 || SelectedFavoriteIndex >= FavoritePlayers.Count)
		{
			await alertService.ShowToastAsync(Text.SelectFavorite);
			return;
		}

		try
		{
			await navigationService.GoToPlayerDetailAsync(FavoritePlayers[SelectedFavoriteIndex].Id);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}

}
