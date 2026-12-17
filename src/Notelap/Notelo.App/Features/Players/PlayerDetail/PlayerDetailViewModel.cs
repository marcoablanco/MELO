namespace Notelo.App.Features.Players.PlayerDetail;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Players.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using ReactiveUI.SourceGenerators;

public partial class PlayerDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private PlayerModel? player;
	private uint playerId;
	private List<ResumeTournamentModel> tournaments;

	public PlayerDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		Name = string.Empty;
		Details = string.Empty;
		RatingHistory = string.Empty;
		FavoriteButtonText = Text.Favorite;
		TournamentNames = new List<string>();
		SelectedTournamentIndex = -1;
		tournaments = new List<ResumeTournamentModel>();
		EditCommand = CreateCommand(EditAsync);
		FavoriteCommand = CreateCommand(ToggleFavoriteAsync);
		DeleteCommand = CreateCommand(DeleteAsync);
		OpenTournamentCommand = CreateCommand(OpenTournamentAsync);
	}

	[Reactive]
	public partial string Name { get; private set; }

	[Reactive]
	public partial string Details { get; private set; }

	[Reactive]
	public partial string RatingHistory { get; private set; }

	[Reactive]
	public partial string FavoriteButtonText { get; private set; }

	[Reactive]
	public partial List<string> TournamentNames { get; private set; }

	[Reactive]
	public partial int SelectedTournamentIndex { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> FavoriteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenTournamentCommand { get; }

	public void SetData(uint id)
	{
		if (id == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		playerId = id;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadAsync();
	}

	private async Task LoadAsync()
	{
		try
		{
			player = await playersService.GetAsync(playerId);
			tournaments = await playersService.GetTournamentResumesAsync(playerId);
			var ratingHistory = await playersService.GetRatingHistoryAsync(playerId);
			TournamentNames = tournaments.Select(tournament => tournament.Name).ToList();
			SelectedTournamentIndex = -1;
			Name = player.Name;
			var birthYear = player.BirthYear?.ToString(CultureInfo.CurrentUICulture) ?? "—";
			var gender = player.Gender ?? "—";
			var club = player.Club ?? "—";
			var identifiers = player.Identifiers.Count == 0
				? Text.NoIdentifiers
				: string.Join(Environment.NewLine, player.Identifiers.Select(item =>
					$"{item.FederationName}: {item.Identifier}"));
			Details = string.Format(CultureInfo.CurrentUICulture, Text.PlayerDetailsFormat,
				birthYear, gender, club, player.FideKFactor, identifiers);
			RatingHistory = ratingHistory.Count == 0
				? Text.NoRatingHistory
				: string.Join(Environment.NewLine, ratingHistory.Select(entry =>
					string.Format(CultureInfo.CurrentUICulture, Text.RatingHistoryEntryFormat,
						entry.StartDate.ToString("d", CultureInfo.CurrentUICulture),
						entry.TournamentName,
						entry.FideRating?.ToString(CultureInfo.CurrentUICulture) ?? Text.NoRating,
						entry.FadaRating?.ToString(CultureInfo.CurrentUICulture) ?? Text.NoRating)));
			FavoriteButtonText = player.IsFavorite ? Text.Unfavorite : Text.Favorite;
		}
		catch (Exception exception)
		{
			player = null;
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private async Task OpenTournamentAsync()
	{
		if (SelectedTournamentIndex < 0 || SelectedTournamentIndex >= tournaments.Count)
		{
			await alertService.ShowToastAsync(Text.SelectTournament);
			return;
		}

		try
		{
			await navigationService.GoToTournamentDetailAsync(tournaments[SelectedTournamentIndex].Id);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}

	private async Task EditAsync()
	{
		if (player is null)
		{
			await alertService.ShowToastAsync(Text.LoadError);
			return;
		}

		try
		{
			await navigationService.GoToEditPlayerAsync(player.Id, false, null);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.OpenError);
		}
	}

	private async Task ToggleFavoriteAsync()
	{
		if (player is null)
			return;

		try
		{
			player.IsFavorite = !player.IsFavorite;
			await playersService.SaveAsync(player);
			FavoriteButtonText = player.IsFavorite ? Text.Unfavorite : Text.Favorite;
		}
		catch (Exception exception)
		{
			player.IsFavorite = !player.IsFavorite;
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SaveError);
		}
	}

	private async Task DeleteAsync()
	{
		if (player is null)
			return;
		var confirmed = await alertService.ShowConfirmationAsync(Text.DeletePlayer, Text.DeleteConfirm,
			Text.DeletePlayer, Text.Cancel);
		if (!confirmed)
			return;

		try
		{
			await playersService.DeleteAsync(playerId);
			await navigationService.GoBackAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.DeleteError);
		}
	}
}