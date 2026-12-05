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
	private readonly ITournamentService tournamentService;
	private readonly INavigationService navigationService;
	private readonly IPlayerTournamentService playerTournamentService;
	private readonly IProfileService profileService;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournamentService = serviceProvider.GetRequiredService<ITournamentService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playerTournamentService = serviceProvider.GetRequiredService<IPlayerTournamentService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		SearchCommand = CreateCommand(navigationService.GoToTournamentSearchAsync);
		OpenTournamentUrlCommand = CreateCommand(OpenTournamentUrlAsync);
		ProfilesCommand = CreateCommand(navigationService.GoToProfilesAsync);
		SettingsCommand = CreateCommand(navigationService.GoToSettingsAsync);
		OpenPlayerTournamentCommand = CreateCommand<PlayerTournamentModel>(OpenPlayerTournamentAsync);

		ActiveProfileName = string.Empty;
		TournamentUrl = string.Empty;
		PlayerTournaments = new List<PlayerTournamentModel>();
	}

	[Reactive]
	public partial string ActiveProfileName { get; set; }

	[Reactive]
	public partial string TournamentUrl { get; set; }

	[Reactive]
	public partial List<PlayerTournamentModel> PlayerTournaments { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SearchCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenTournamentUrlCommand { get; }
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
			PlayerTournaments = await playerTournamentService.GetRecentAsync(profile.DbProfileId, 5);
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

	private async Task OpenTournamentUrlAsync()
	{
		try
		{
			var profile = await profileService.GetActiveAsync();
			if (profile is null)
				throw new InvalidOperationException("An active profile is required.");

			var playerTournament = await tournamentService.ImportAsync(TournamentUrl, profile.DbProfileId);
			await navigationService.GoToCachedPlayerTournamentDetailAsync(playerTournament.DbCachedPlayerTournamentDetailsId
				?? throw new InvalidOperationException("The cached player tournament ID is missing."));
		}
		catch (ArgumentException ex)
		{
			analyticsService.TrackError(ex);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.InvalidUrl, Text.Dismiss);
		}
		catch (Exception ex)
		{
			analyticsService.TrackError(ex);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.TournamentLoadFailed, Text.Dismiss);
		}
	}
}
