namespace Notelo.App.Features.Tournaments.EditParticipation;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Players;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class EditParticipationViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly IPlayersService playersService;
	private readonly ITournamentParticipationsService participationsService;
	private readonly ITournamentsService tournamentsService;
	private uint tournamentId;
	private uint? participationId;
	private uint? playerId;
	private TournamentModel? tournament;
	private ParticipationModel? participation;
	private bool returnToCaller;
	private bool returnThroughSearch;
	private Action<uint>? onSelected;

	public EditParticipationViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		playersService = serviceProvider.GetRequiredService<IPlayersService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		PlayerName = string.Empty;
		Club = string.Empty;
		FideRatingText = string.Empty;
		FadaRatingText = string.Empty;
		FideKFactorText = string.Empty;
		FadaKFactorText = string.Empty;
		IsCreating = true;
		IsPlayerNameEditable = true;
		Title = Text.CreateParticipationTitle;
		SaveCommand = CreateCommand(SaveAsync);
		CancelCommand = CreateCommand(navigationService.GoBackAsync);
	}

	[Reactive]
	public partial string PlayerName { get; set; }

	[Reactive]
	public partial string Club { get; set; }

	[Reactive]
	public partial string FideRatingText { get; set; }

	[Reactive]
	public partial string FadaRatingText { get; set; }

	[Reactive]
	public partial string FideKFactorText { get; set; }

	[Reactive]
	public partial string FadaKFactorText { get; set; }

	[Reactive]
	public partial bool IsCreating { get; private set; }

	[Reactive]
	public partial bool IsPlayerNameEditable { get; private set; }

	[Reactive]
	public partial bool IsFideRatingVisible { get; private set; }

	[Reactive]
	public partial bool IsFadaRatingVisible { get; private set; }

	[Reactive]
	public partial bool IsNationalRatingUnavailable { get; private set; }

	[Reactive]
	public partial string Title { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CancelCommand { get; }

	public void SetData(uint id, uint? participation, uint? player, bool returnAfterSave = false,
		bool returnFromSearch = false, Action<uint>? onSaved = null)
	{
		if (id == 0)
			throw new ArgumentOutOfRangeException(nameof(id));
		if (participation.HasValue && participation.Value == 0)
			throw new ArgumentOutOfRangeException(nameof(participation));
		if (player.HasValue && player.Value == 0)
			throw new ArgumentOutOfRangeException(nameof(player));
		tournamentId = id;
		participationId = participation;
		playerId = player;
		returnToCaller = returnAfterSave;
		returnThroughSearch = returnFromSearch;
		onSelected = onSaved;
		IsCreating = !participation.HasValue;
		Title = IsCreating ? Text.CreateParticipationTitle : Text.EditParticipationTitle;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		try
		{
			tournament = await tournamentsService.GetAsync(tournamentId);
			participation = await participationsService.GetAsync(tournamentId, participationId, playerId);
			if (participationId.HasValue && playerId.HasValue)
			{
				var linkedPlayer = await playersService.GetAsync(playerId.Value);
				participation.PlayerId = linkedPlayer.Id;
				participation.PlayerName = linkedPlayer.Name;
			}

			PlayerName = participation.PlayerName;
			Club = participation.Club ?? string.Empty;
			FideRatingText = Format(participation.FideRating);
			FadaRatingText = Format(participation.FadaRating);
			FideKFactorText = Format(participation.FideKFactor);
			FadaKFactorText = Format(participation.FadaKFactor);
			IsPlayerNameEditable = !participation.PlayerId.HasValue;
			IsFideRatingVisible = true;
			IsFadaRatingVisible = !tournament.NationalFederationId.HasValue ||
								  tournament.NationalFederationId == FederationModel.FadaId;
			IsNationalRatingUnavailable = tournament.NationalFederationId.HasValue &&
										  tournament.NationalFederationId != FederationModel.FadaId;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationLoadError);
		}
	}

	private async Task SaveAsync()
	{
		if (!ValidateControls() || participation is null || tournament is null)
			return;
		if (PlayerName.IsNullOrWhiteSpace())
		{
			await alertService.ShowToastAsync(Text.InvalidParticipation);
			return;
		}

		uint savedId;
		try
		{
			participation.PlayerName = PlayerName.Trim();
			participation.Club = Normalize(Club);
			participation.FideRating = IsFideRatingVisible ? ParseOptionalInteger(FideRatingText) : participation.FideRating;
			participation.FadaRating = IsFadaRatingVisible ? ParseOptionalInteger(FadaRatingText) : participation.FadaRating;
			participation.FideKFactor = IsFideRatingVisible ? ParseOptionalInteger(FideKFactorText) : participation.FideKFactor;
			participation.FadaKFactor = IsFadaRatingVisible ? ParseOptionalInteger(FadaKFactorText) : participation.FadaKFactor;
			savedId = await participationsService.SaveAsync(participation);
			participation.Id = savedId;
		}
		catch (ArgumentException exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.InvalidParticipation);
			return;
		}
		catch (Notelo.Logic.Services.Database.Exceptions.DbException exception)
			when (exception.Error == Notelo.Logic.Services.Database.Exceptions.DbErrorEnum.Duplicate)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationDuplicatePlayer);
			return;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationSaveError);
			return;
		}

		try
		{
			onSelected?.Invoke(savedId);
			await navigationService.GoBackAsync();
			if (returnThroughSearch)
				await navigationService.GoBackAsync();
			if (participationId.HasValue && playerId.HasValue)
				await navigationService.GoBackAsync();
			if (IsCreating && !returnToCaller)
				await navigationService.GoToParticipationDetailAsync(tournamentId, savedId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationSavedNavigationError);
		}
	}

	private string Format(int? value)
	{
		return value?.ToString(CultureInfo.CurrentUICulture) ?? string.Empty;
	}

	private int? ParseOptionalInteger(string value)
	{
		if (value.IsNullOrWhiteSpace())
			return null;
		return int.Parse(value, NumberStyles.None, CultureInfo.CurrentUICulture);
	}

	private string? Normalize(string value)
	{
		return value.IsNullOrWhiteSpace() ? null : value.Trim();
	}
}