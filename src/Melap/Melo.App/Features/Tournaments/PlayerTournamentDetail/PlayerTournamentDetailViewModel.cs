namespace Melo.App.Features.Tournaments.PlayerTournamentDetail;

using Melo.App.Bases;
using Melo.App.Bases.Strings;
using Melo.App.Services.Alerts;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Profiles;
using Melo.Logic.Services.Tournaments;
using Melo.Logic.Models;
using ReactiveUI.SourceGenerators;

public partial class PlayerTournamentDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly ITournamentService tournamentService;
	private readonly IProfileService profileService;
	private uint? playerTournamentId;

	public PlayerTournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournamentService = serviceProvider.GetRequiredService<ITournamentService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();

		TournamentName = string.Empty;
		PlayerName = string.Empty;
		PlayerTournament = null;
		CanRefresh = false;
		RefreshCommand = CreateCommand(RefreshAsync);
	}

	[Reactive]
	public partial string TournamentName { get; set; }

	[Reactive]
	public partial string PlayerName { get; set; }

	[Reactive]
	public partial PlayerTournamentModel? PlayerTournament { get; set; }

	[Reactive]
	public partial bool CanRefresh { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> RefreshCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		if (playerTournamentId is null)
			return;

		try
		{
			await LoadAsync();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}

	public void SetData(uint? playerTournamentId)
	{
		this.playerTournamentId = playerTournamentId;
	}

	private async Task LoadAsync()
	{
		if (!playerTournamentId.HasValue)
			throw new InvalidOperationException("The player tournament is unavailable.");

		var details = await tournamentService.GetAsync(playerTournamentId.Value);
		var profile = await profileService.GetActiveAsync();
		ShowPlayerTournament(details, profile?.DbProfileId);
	}

	private void ShowPlayerTournament(PlayerTournamentModel details, uint? activeProfileId)
	{
		TournamentName = details.TournamentName;
		PlayerName = details.PlayerName;
		PlayerTournament = details;
		CanRefresh = activeProfileId.HasValue && details.DbProfileId == activeProfileId;
	}

	private async Task RefreshAsync()
	{
		try
		{
			if (!playerTournamentId.HasValue)
				throw new InvalidOperationException("The player tournament is unavailable.");

			var profile = await profileService.GetActiveAsync()
				?? throw new InvalidOperationException("An active profile is required.");
			var details = await tournamentService.UpdatePlayerTournamentAsync(playerTournamentId.Value, profile.DbProfileId);
			ShowPlayerTournament(details, profile.DbProfileId);
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}
}
