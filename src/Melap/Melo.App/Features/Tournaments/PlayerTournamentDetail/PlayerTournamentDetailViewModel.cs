namespace Melo.App.Features.Tournaments.PlayerTournamentDetail;

using Melo.App.Bases;
using Melo.App.Bases.Strings;
using Melo.App.Services.Alerts;
using Melo.Logic.Services.Analytics;
using Melo.Logic.Services.Tournaments;
using Melo.Logic.Models;
using ReactiveUI.SourceGenerators;

public partial class PlayerTournamentDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly ITournamentService tournamentService;
	private uint? playerTournamentId;
	private uint? cachedPlayerTournamentId;

	public PlayerTournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		tournamentService = serviceProvider.GetRequiredService<ITournamentService>();

		TournamentName = string.Empty;
		PlayerName = string.Empty;
		PlayerTournament = null;
		RefreshCommand = CreateCommand(RefreshAsync);
	}

	[Reactive]
	public partial string TournamentName { get; set; }

	[Reactive]
	public partial string PlayerName { get; set; }

	[Reactive]
	public partial PlayerTournamentModel? PlayerTournament { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> RefreshCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();

		if (playerTournamentId is null && cachedPlayerTournamentId is null)
			return;

		try
		{
			if (playerTournamentId.HasValue)
			{
				var cached = await tournamentService.GetAssociatedAsync(playerTournamentId.Value);
				cachedPlayerTournamentId = cached.DbCachedPlayerTournamentDetailsId;
				playerTournamentId = null;
			}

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

	public void SetData(PlayerTournamentModel playerTournament)
	{
		PlayerTournament = playerTournament;
		TournamentName = playerTournament.Name;
		PlayerName = string.Empty;
	}

	public void SetCachedData(uint id)
	{
		cachedPlayerTournamentId = id;
	}

	private async Task LoadAsync()
	{
		if (!cachedPlayerTournamentId.HasValue)
			throw new InvalidOperationException("The cached player tournament is unavailable.");

		var details = await tournamentService.GetAsync(cachedPlayerTournamentId.Value);
		TournamentName = details.Name;
		PlayerName = string.Empty;
		PlayerTournament = details;
	}

	private async Task RefreshAsync()
	{
		try
		{
			if (!cachedPlayerTournamentId.HasValue)
				throw new InvalidOperationException("The cached player tournament is unavailable.");

			await tournamentService.RefreshAsync(cachedPlayerTournamentId.Value);
			await LoadAsync();
		}
		catch (Exception exception)
		{
			analyticsService.TrackError(exception);
			await alertService.ShowAlertAsync(Text.ErrorTitle, Text.Error, Text.Dismiss);
		}
	}
}
