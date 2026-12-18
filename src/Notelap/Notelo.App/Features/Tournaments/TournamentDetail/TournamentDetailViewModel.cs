namespace Notelo.App.Features.Tournaments.TournamentDetail;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Navigation;
using Notelo.App.Services.Alerts;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class TournamentDetailViewModel : BaseViewModel
{
	private readonly INavigationService navigationService;
	private readonly ITournamentsService tournamentsService;
	private readonly ITournamentParticipationsService participationsService;
	private readonly IPlayersService playersService;
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private uint tournamentId;
	private TournamentModel? tournament;
	private List<ParticipationModel> participants;
	private List<PlayerModel> favoritePlayers;

	public TournamentDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		Name = string.Empty;
		Details = string.Empty;
		Participants = new List<ParticipantUIModel>();
		FavoritePlayerNames = new List<string>();
		SelectedFavoriteIndex = -1;
		participants = new List<ParticipationModel>();
		favoritePlayers = new List<PlayerModel>();
		EditCommand = CreateCommand(EditAsync);
		DeleteCommand = CreateCommand(DeleteAsync);
		SearchPlayerCommand = CreateCommand(SearchPlayerAsync);
		AddAnonymousCommand = CreateCommand(AddAnonymousAsync);
		OpenParticipationCommand = CreateCommand<uint>(OpenParticipationAsync);
		AddFavoriteCommand = CreateCommand(AddFavoriteAsync);
		OpenRoundsCommand = CreateCommand(OpenRoundsAsync);
	}

	[Reactive]
	public partial string Name { get; private set; }

	[Reactive]
	public partial string Details { get; private set; }

	[Reactive]
	public partial List<ParticipantUIModel> Participants { get; private set; }

	[Reactive]
	public partial List<string> FavoritePlayerNames { get; private set; }

	[Reactive]
	public partial int SelectedFavoriteIndex { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddAnonymousCommand { get; }
	public ReactiveCommand<uint, RxVoid> OpenParticipationCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddFavoriteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenRoundsCommand { get; }

	public void SetData(uint id)
	{
		if (id == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		tournamentId = id;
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
			tournament = await tournamentsService.GetAsync(tournamentId);
			Name = tournament.Name;
			var isFide = tournament.IsFide;
			var federations = await tournamentsService.GetNationalFederationsAsync();
			var federationName = tournament.NationalFederationId.HasValue
				? federations.SingleOrDefault(item => item.Id == tournament.NationalFederationId.Value)?.Name ?? Text.Unavailable
				: Text.NoNationalFederation;
			Details = string.Format(CultureInfo.CurrentUICulture, Text.TournamentDetailsFormat,
				tournament.StartDate.ToString("d", CultureInfo.CurrentUICulture),
				tournament.EndDate?.ToString("d", CultureInfo.CurrentUICulture) ?? Text.Unavailable,
				tournament.Location ?? Text.Unavailable,
				isFide ? Text.Yes : Text.No,
				federationName,
				tournament.GameDuration?.TotalMinutes.ToString("0.#", CultureInfo.CurrentUICulture) ?? Text.Unavailable,
				tournament.GameIncrement?.TotalSeconds.ToString("0.#", CultureInfo.CurrentUICulture) ?? Text.Unavailable,
				tournament.NationalKFactor?.ToString(CultureInfo.CurrentUICulture) ?? Text.Unavailable);
			participants = await participationsService.GetAllAsync(tournamentId);
			Participants = participants.Select(participant =>
				new ParticipantUIModel(participant.Id,
					string.IsNullOrWhiteSpace(participant.PlayerName) ? Text.AnonymousOpponent : participant.PlayerName,
					FormatParticipant(participant, isFide),
					OpenParticipationCommand)).ToList();
			favoritePlayers = (await playersService.SearchAsync(null))
				.Where(player => player.IsFavorite &&
					participants.All(participation => participation.PlayerId != player.Id))
				.ToList();
			FavoritePlayerNames = favoritePlayers.Select(player => player.Name).ToList();
			SelectedFavoriteIndex = -1;
		}
		catch (Exception exception)
		{
			tournament = null;
			participants = new List<ParticipationModel>();
			Participants = new List<ParticipantUIModel>();
			favoritePlayers = new List<PlayerModel>();
			FavoritePlayerNames = new List<string>();
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentLoadError);
		}
	}

	private string FormatParticipant(ParticipationModel participation, bool isFide)
	{
		var culture = CultureInfo.CurrentUICulture;
		var fadaRating = participation.FadaRating?.ToString(culture) ?? Text.NoRating;
		var fadaChange = participation.FadaRatingChange?.ToString("0.##", culture) ?? Text.NoCalculatedChange;
		if (!isFide)
			return string.Format(culture, Text.ParticipantFadaFormat, fadaRating, fadaChange);

		return string.Format(culture, Text.ParticipantFormat,
			participation.FideRating?.ToString(culture) ?? Text.NoRating,
			participation.FideRatingChange?.ToString("0.##", culture) ?? Text.NoCalculatedChange,
			fadaRating, fadaChange);
	}

	private async Task EditAsync()
	{
		if (tournament is null)
		{
			await alertService.ShowToastAsync(Text.TournamentLoadError);
			return;
		}

		try
		{
			await navigationService.GoToEditTournamentAsync(tournament);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentLoadError);
		}
	}

	private async Task OpenRoundsAsync()
	{
		try
		{
			await navigationService.GoToRoundsAsync(tournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.RoundsLoadError);
		}
	}

	private async Task SearchPlayerAsync()
	{
		try
		{
			await navigationService.GoToSearchPlayerForTournamentAsync(tournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task AddAnonymousAsync()
	{
		try
		{
			await navigationService.GoToEditParticipationAsync(tournamentId, null, null);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task OpenParticipationAsync(uint participationId)
	{
		try
		{
			await navigationService.GoToParticipationDetailAsync(tournamentId, participationId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task AddFavoriteAsync()
	{
		if (SelectedFavoriteIndex < 0 || SelectedFavoriteIndex >= favoritePlayers.Count)
		{
			await alertService.ShowToastAsync(Text.SelectFavorite);
			return;
		}
		try
		{
			await navigationService.GoToEditParticipationAsync(tournamentId, null,
				favoritePlayers[SelectedFavoriteIndex].Id);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task DeleteAsync()
	{
		var confirmed = await alertService.ShowConfirmationAsync(Text.DetailTitle,
			Text.TournamentDeleteConfirm, Text.DeleteTournament, Text.Cancel);
		if (!confirmed)
			return;
		try
		{
			await tournamentsService.DeleteAsync(tournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentDeleteError);
			return;
		}
		try
		{
			await navigationService.GoBackAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentDeleteNavigationError);
		}
	}
}
