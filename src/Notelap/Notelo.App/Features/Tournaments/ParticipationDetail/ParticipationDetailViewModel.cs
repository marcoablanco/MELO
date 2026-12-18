namespace Notelo.App.Features.Tournaments.ParticipationDetail;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Rounds;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class ParticipationDetailViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly ITournamentParticipationsService participationsService;
	private readonly IRoundsService roundsService;
	private readonly IGamesService gamesService;
	private readonly IRoundResultsWithoutOpponentService roundResultsWithoutOpponentService;
	private readonly ITournamentsService tournamentsService;
	private uint tournamentId;
	private uint participationId;

	public ParticipationDetailViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
		roundsService = serviceProvider.GetRequiredService<IRoundsService>();
		gamesService = serviceProvider.GetRequiredService<IGamesService>();
		roundResultsWithoutOpponentService = serviceProvider.GetRequiredService<IRoundResultsWithoutOpponentService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		Rounds = new List<RoundUIModel>();
		Name = string.Empty;
		Details = string.Empty;
		IsLinked = false;
		EditCommand = CreateCommand(EditAsync);
		LinkPlayerCommand = CreateCommand(LinkPlayerAsync);
		MakeAnonymousCommand = CreateCommand(MakeAnonymousAsync);
		OpenRoundCommand = CreateCommand<uint>(OpenRoundAsync);
		AddRoundCommand = CreateCommand(AddRoundAsync);
		AddSoloCommand = CreateCommand(AddSoloAsync);
		RetryCommand = CreateCommand(LoadAsync);
	}

	[Reactive]
	public partial string Name { get; private set; }

	[Reactive]
	public partial string Details { get; private set; }

	[Reactive]
	public partial bool IsLinked { get; private set; }

	[Reactive]
	public partial List<RoundUIModel> Rounds { get; private set; }

	[Reactive]
	public partial bool IsLoaded { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> LinkPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> MakeAnonymousCommand { get; }
	public ReactiveCommand<uint, RxVoid> OpenRoundCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddRoundCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddSoloCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> RetryCommand { get; }

	public void SetData(uint id, uint participation)
	{
		if (id == 0 || participation == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		tournamentId = id;
		participationId = participation;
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
			var participants = await participationsService.GetAllAsync(tournamentId);
			var participation = participants.Single(item => item.Id == participationId);
			var tournament = await tournamentsService.GetAsync(tournamentId);
			Name = string.IsNullOrWhiteSpace(participation.PlayerName) ? Text.AnonymousOpponent : participation.PlayerName;
			Details = string.Format(CultureInfo.CurrentUICulture, Text.ParticipationDetailsFormat,
				Name,
				participation.Club ?? Text.Unavailable,
				Format(participation.FideRating),
				Format(participation.FideKFactor),
				Format(participation.FideRatingChange),
				Format(participation.FadaRating),
				Format(participation.FadaKFactor),
				Format(participation.FadaRatingChange));
			IsLinked = participation.PlayerId.HasValue;
			var names = participants.ToDictionary(item => item.Id,
				item => string.IsNullOrWhiteSpace(item.PlayerName) ? Text.AnonymousOpponent : item.PlayerName);
			var loadedRounds = await roundsService.GetAllAsync(tournamentId);
			var items = new List<RoundUIModel>();
			foreach (var round in loadedRounds)
			{
				var games = await gamesService.GetAllAsync(tournamentId, round.Id);
				var game = games.SingleOrDefault(item =>
					item.FirstParticipationId == participationId || item.SecondParticipationId == participationId);
				var results = await roundResultsWithoutOpponentService.GetAllAsync(tournamentId, round.Id);
				var result = results.SingleOrDefault(item => item.ParticipationId == participationId);
				string? description = null;
				if (game is not null)
				{
					var opponentId = game.FirstParticipationId == participationId
						? game.SecondParticipationId : game.FirstParticipationId;
					var points = game.FirstParticipationId == participationId ? game.FirstPoints : game.SecondPoints;
					description = string.Format(CultureInfo.CurrentUICulture, Text.PersonalGameFormat,
						names[opponentId], points?.ToString(CultureInfo.CurrentUICulture) ?? Text.GamePending);
					if (points.HasValue)
					{
						var first = game.FirstParticipationId == participationId;
						var fide = first ? game.FirstFideRatingChange : game.SecondFideRatingChange;
						var fada = first ? game.FirstFadaRatingChange : game.SecondFadaRatingChange;
						if (tournament.IsFide && !fide.HasValue)
							description += Text.PersonalFideNotCalculated;
						if (tournament.NationalFederationId == FederationModel.FadaId && !fada.HasValue)
							description += Text.PersonalFadaNotCalculated;
					}
				}
				else if (result is not null)
				{
					var types = new List<string> { Text.SoloAssigned, Text.SoloRequested, Text.SoloRest, Text.SoloNoPoints, Text.SoloForfeit };
					description = string.Format(CultureInfo.CurrentUICulture, Text.SoloFormat,
						participation.PlayerName, types[(int)result.Type - 1], result.Points);
				}
				if (description is not null)
				{
					var title = string.Format(CultureInfo.CurrentUICulture, Text.PersonalRoundFormat,
						round.Number, description);
					items.Add(new RoundUIModel(round.Id, title, OpenRoundCommand));
				}
			}
			Rounds = items;
			IsLoaded = true;
		}
		catch (Exception exception)
		{
			IsLoaded = false;
			Rounds = new List<RoundUIModel>();
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationLoadError);
		}
	}

	private async Task AddRoundAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.ParticipationLoadError);
			return;
		}
		try
		{
			await navigationService.GoToAddPersonalGameAsync(tournamentId, participationId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task OpenRoundAsync(uint roundId)
	{
		try
		{
			await navigationService.GoToPersonalGamesAsync(tournamentId, roundId, participationId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task AddSoloAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.ParticipationLoadError);
			return;
		}
		try
		{
			await navigationService.GoToAddPersonalSoloAsync(tournamentId, participationId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task EditAsync()
	{
		try
		{
			await navigationService.GoToEditParticipationAsync(tournamentId, participationId, null);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task MakeAnonymousAsync()
	{
		if (!IsLinked)
			return;
		var confirmed = await alertService.ShowConfirmationAsync(Text.MakeAnonymous,
			Text.MakeAnonymousConfirm, Text.MakeAnonymous, Text.Cancel);
		if (!confirmed)
			return;

		try
		{
			await participationsService.MakeAnonymousAsync(tournamentId, participationId);
			await LoadAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationSaveError);
		}
	}

	private async Task LinkPlayerAsync()
	{
		if (IsLinked)
			return;
		try
		{
			await navigationService.GoToSearchPlayerForParticipationAsync(tournamentId, participationId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private string Format(int? value)
	{
		return value?.ToString(CultureInfo.CurrentUICulture) ?? Text.NoRating;
	}

	private string Format(decimal? value)
	{
		return value?.ToString("0.##", CultureInfo.CurrentUICulture) ?? Text.Unavailable;
	}
}