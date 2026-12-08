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
	private readonly IProfileService profileService;

	public DashboardViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournamentService = serviceProvider.GetRequiredService<ITournamentService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		SearchCommand = CreateCommand(OpenTournamentSearchAsync);
		OpenTournamentUrlCommand = CreateCommand<string>(OpenTournamentUrlAsync);
		ProfilesCommand = CreateCommand(OpenProfilesAsync);
		SettingsCommand = CreateCommand(OpenSettingsAsync);
		OpenPlayerTournamentCommand = CreateCommand<ResumePlayerTournamentModel>(OpenPlayerTournamentAsync);


		ActiveProfileName = string.Empty;
		TournamentUrl = string.Empty;
		PlayerTournaments = new List<ResumePlayerTournamentUIModel>();
	}

	[Reactive]
	public partial string ActiveProfileName { get; set; }

	[Reactive]
	public partial string TournamentUrl { get; set; }

	[Reactive]
	public partial List<ResumePlayerTournamentUIModel> PlayerTournaments { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SearchCommand { get; }
	public ReactiveCommand<string, RxVoid> OpenTournamentUrlCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> ProfilesCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SettingsCommand { get; }
	public ReactiveCommand<ResumePlayerTournamentModel, RxVoid> OpenPlayerTournamentCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		await LoadDashboardAsync();
	}

	private async Task LoadDashboardAsync()
	{
		ActiveProfileName = string.Empty;
		PlayerTournaments = new List<ResumePlayerTournamentUIModel>();

		try
		{
			var profile = await profileService.GetActiveAsync();
			if (profile is null)
			{
				await navigationService.GoToCreateProfileAsync();
				return;
			}

			ActiveProfileName = profile.Name;
			var result = await tournamentService.GetLastQueriesAsync(profile.DbProfileId);
			PlayerTournaments = result.Select(rt => ResumePlayerTournamentUIModel.From(rt, OpenPlayerTournamentCommand)).ToList();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}

	private Task OpenTournamentSearchAsync()
	{
		analyticsService.TrackEvent(EventEnum.OpenTournamentSearch, true);
		return navigationService.GoToTournamentSearchAsync();
	}

	private Task OpenProfilesAsync()
	{
		analyticsService.TrackEvent(EventEnum.OpenProfiles, true);
		return navigationService.GoToProfilesAsync();
	}

	private Task OpenSettingsAsync()
	{
		analyticsService.TrackEvent(EventEnum.OpenSettings, true);
		return navigationService.GoToSettingsAsync();
	}

	private Task OpenPlayerTournamentAsync(ResumePlayerTournamentModel playerTournament)
	{
		analyticsService.TrackEvent(EventEnum.OpenPlayerTournament, true);
		return navigationService.GoToPlayerTournamentDetailAsync(playerTournament.DbId);
	}

	private async Task OpenTournamentUrlAsync(string url)
	{
		analyticsService.TrackEvent(EventEnum.OpenLinkTournament, url);
		try
		{
			var profile = await profileService.GetActiveAsync();
			profile.EnsureNotNull();

			PlayerTournamentModel playerTournament;
			try
			{
				playerTournament = await tournamentService.GetFromLinkAsync(url, profile.DbProfileId);
			}
			catch (PlayerTournamentConflictException conflict)
			{
				var confirmed = await alertService.ShowConfirmationAsync(
					Text.ReplacePlayerTitle,
					string.Format(Text.ReplacePlayerMessage, conflict.Existing.PlayerName, conflict.Replacement.PlayerName, conflict.Existing.TournamentName),
					Text.ReplacePlayerAccept,
					Text.ReplacePlayerCancel);
				if (!confirmed)
					return;

				var existingId = conflict.Existing.DbPlayerTournamentId
					?? throw new InvalidOperationException("The existing player tournament has no database identifier.");
				playerTournament = await tournamentService.ReplacePlayerAsync(conflict.Replacement, existingId);
			}
			playerTournament.DbPlayerTournamentId.EnsureNotNull();

			await navigationService.GoToPlayerTournamentDetailAsync(playerTournament.DbPlayerTournamentId);
			TournamentUrl = string.Empty;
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