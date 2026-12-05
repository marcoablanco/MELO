namespace Melo.App.Features.Dashboard;

using Melo.App.Bases;
using Melo.App.Features.Dashboard.Strings;
using Melo.App.Services.Alerts;
using Melo.App.Services.Navigation;
using Melo.Logic.Models;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Profiles;
using Melo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class DashboardViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly IPlayerTournamentService playerTournamentService;
	private readonly IProfileService profileService;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playerTournamentService = serviceProvider.GetRequiredService<IPlayerTournamentService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		SearchCommand = CreateCommand(navigationService.GoToTournamentSearchAsync);
		ProfilesCommand = CreateCommand(navigationService.GoToProfilesAsync);
		SettingsCommand = CreateCommand(navigationService.GoToSettingsAsync);
		OpenPlayerTournamentCommand = CreateCommand<PlayerTournamentModel>(OpenPlayerTournamentAsync);

		ActiveProfileName = string.Empty;
		PlayerTournaments = new List<PlayerTournamentModel>();
	}

	[Reactive]
	public partial string ActiveProfileName { get; set; }

	[Reactive]
	public partial List<PlayerTournamentModel> PlayerTournaments { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SearchCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> ProfilesCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SettingsCommand { get; }
	public ReactiveCommand<PlayerTournamentModel, RxVoid> OpenPlayerTournamentCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		await LoadDashboardAsync();
	}

	private async Task LoadDashboardAsync()
	{
		ActiveProfileName = string.Empty;
		PlayerTournaments = new List<PlayerTournamentModel>();

		try
		{
			var profile = await profileService.GetActiveAsync();
			if (profile is null)
			{
				await navigationService.GoToCreateProfileAsync();
				return;
			}

			ActiveProfileName = profile.Name;
			var playerTournaments = await playerTournamentService.GetRecentAsync(profile.Id, 5);
			PlayerTournaments = playerTournaments.ToList();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}

	private Task OpenPlayerTournamentAsync(PlayerTournamentModel playerTournament)
	{
		return navigationService.GoToPlayerTournamentDetailAsync(playerTournament.Id);
	}
}
