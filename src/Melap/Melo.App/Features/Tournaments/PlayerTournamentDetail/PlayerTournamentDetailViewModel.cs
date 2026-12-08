namespace Melo.App.Features.Tournaments.PlayerTournamentDetail;

using Melo.App.Bases;
using Melo.App.Bases.Strings;
using Melo.App.Services.Alerts;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Profiles;
using Melo.Logic.Services.Ratings;
using Melo.Logic.Services.Tournaments;
using Melo.Logic.Models;
using ReactiveUI.SourceGenerators;
using DetailText = Melo.App.Features.Tournaments.PlayerTournamentDetail.Strings.Text;

public partial class PlayerTournamentDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly ITournamentService tournamentService;
	private readonly IProfileService profileService;
	private readonly IRatingsService ratingsService;
	private uint? playerTournamentId;

	public PlayerTournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournamentService = serviceProvider.GetRequiredService<ITournamentService>();
		profileService = serviceProvider.GetRequiredService<IProfileService>();
		ratingsService = serviceProvider.GetRequiredService<IRatingsService>();

		TournamentName = string.Empty;
		PlayerName = string.Empty;
		PlayerTournament = null;
		CanRefresh = false;
		GameMinutes = string.Empty;
		IncrementSeconds = string.Empty;
		NeedsTimeControl = false;
		RefreshCommand = CreateCommand(RefreshAsync);
		CalculateGameCommand = CreateCommand<TournamentGameModel>(CalculateGameAsync);
		CalculateTournamentCommand = CreateCommand(CalculateTournamentAsync);
	}

	[Reactive]
	public partial string TournamentName { get; set; }

	[Reactive]
	public partial string PlayerName { get; set; }

	[Reactive]
	public partial PlayerTournamentModel? PlayerTournament { get; set; }

	[Reactive]
	public partial bool CanRefresh { get; set; }

	[Reactive]
	public partial string GameMinutes { get; set; }

	[Reactive]
	public partial string IncrementSeconds { get; set; }

	[Reactive]
	public partial bool NeedsTimeControl { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> RefreshCommand { get; }
	public ReactiveCommand<TournamentGameModel, RxVoid> CalculateGameCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CalculateTournamentCommand { get; }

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
		if (this.playerTournamentId != playerTournamentId)
		{
			GameMinutes = string.Empty;
			IncrementSeconds = string.Empty;
		}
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
		NeedsTimeControl = !details.GameDuration.HasValue || !details.GameIncrement.HasValue;
		if (details.GameDuration.HasValue)
			GameMinutes = details.GameDuration.Value.TotalMinutes.ToString();
		if (details.GameIncrement.HasValue)
			IncrementSeconds = details.GameIncrement.Value.TotalSeconds.ToString();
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

	private async Task CalculateGameAsync(TournamentGameModel game)
	{
		await CalculateAsync(new List<TournamentGameModel> { game });
	}

	private async Task CalculateTournamentAsync()
	{
		if (PlayerTournament is not null)
			await CalculateAsync(PlayerTournament.Games.ToList());
	}

	private async Task CalculateAsync(List<TournamentGameModel> games)
	{
		if (PlayerTournament is null)
			return;

		try
		{
			var duration = PlayerTournament.GameDuration;
			var increment = PlayerTournament.GameIncrement;
			if (!duration.HasValue || !increment.HasValue)
			{
				if (!int.TryParse(GameMinutes, out var minutes) || minutes < 0
					|| !int.TryParse(IncrementSeconds, out var seconds) || seconds < 0)
				{
					await alertService.ShowAlertAsync(Text.ErrorTitle, DetailText.InvalidTimeControl, Text.Dismiss);
					return;
				}
				duration = TimeSpan.FromMinutes(minutes);
				increment = TimeSpan.FromSeconds(seconds);
			}

			var kFactor = ratingsService.GetNationalKFactor(duration.Value, increment.Value);
			if (!kFactor.HasValue)
			{
				await alertService.ShowAlertAsync(Text.ErrorTitle, DetailText.UnsupportedTimeControl, Text.Dismiss);
				return;
			}

			if (NeedsTimeControl)
			{
				await tournamentService.SetTimeControlAsync(PlayerTournament.DbPlayerTournamentId!.Value, duration.Value, increment.Value);
				PlayerTournament.GameDuration = duration;
				PlayerTournament.GameIncrement = increment;
				NeedsTimeControl = false;
			}
			PlayerTournament.NationalKFactor = kFactor.Value;
			var variations = await ratingsService.GetVariationAsync(games);
			await LoadAsync();
			if (variations.Any(variation => !variation.HasValue))
				await alertService.ShowAlertAsync(Text.ErrorTitle, DetailText.MissingRatingData, Text.Dismiss);
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}
}
