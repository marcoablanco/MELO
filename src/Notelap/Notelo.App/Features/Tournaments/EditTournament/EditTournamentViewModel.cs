namespace Notelo.App.Features.Tournaments.EditTournament;

using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Navigation;
using Notelo.App.Services.Alerts;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Ratings.Fada;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class EditTournamentViewModel : BaseViewModel
{
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private readonly ITournamentsService tournamentsService;
	private readonly IFadaRatingsService fadaRatingsService;
	private readonly IAlertService alertService;
	private uint tournamentId;
	private bool isNationalKFactorCustomized;

	public EditTournamentViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		fadaRatingsService = serviceProvider.GetRequiredService<IFadaRatingsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();


		Name = string.Empty;
		StartDate = DateOnly.FromDateTime(DateTime.Today);
		EndDate = null;
		Location = string.Empty;
		GameDuration = null;
		GameIncrement = null;
		IsFide = false;
		NationalFederationId = null;
		NationalFederations = new List<FederationModel>();
		NationalKFactor = null;
		isNationalKFactorCustomized = false;
		IsCreating = false;

		SaveCommand = CreateCommand(SaveCommandExecuteAsync);
		CancelCommand = CreateCommand(CancelCommandExecuteAsync);
	}

	[Reactive]
	public partial string Name { get; set; }

	[Reactive]
	public partial DateOnly? StartDate { get; set; }

	[Reactive]
	public partial DateOnly? EndDate { get; set; }

	[Reactive]
	public partial string Location { get; set; }

	[Reactive]
	public partial TimeSpan? GameDuration { get; set; }

	[Reactive]
	public partial TimeSpan? GameIncrement { get; set; }

	[Reactive]
	public partial bool IsFide { get; set; }

	[Reactive]
	public partial uint? NationalFederationId { get; set; }

	public List<FederationModel> NationalFederations { get; private set; }

	[Reactive]
	public partial int? NationalKFactor { get; set; }

	[Reactive]
	public partial bool IsCreating { get; private set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; set; }
	public ReactiveCommand<RxVoid, RxVoid> CancelCommand { get; set; }

	/// <param name="tournament">The tournament to edit, or null when creating one.</param>
	public void SetData(TournamentModel? tournament)
	{
		if (tournament is not null && tournament.Id == 0)
			throw new ArgumentException("An existing tournament must have an identifier.", nameof(tournament));

		IsCreating = tournament is null;
		if (tournament is null)
		{
			tournamentId = 0;
			Name = string.Empty;
			StartDate = DateOnly.FromDateTime(DateTime.Today);
			EndDate = null;
			Location = string.Empty;
			GameDuration = null;
			GameIncrement = null;
			IsFide = false;
			NationalFederationId = null;
			NationalKFactor = null;
			return;
		}

		tournamentId = tournament.Id;
		Name = tournament.Name;
		StartDate = tournament.StartDate;
		EndDate = tournament.EndDate;
		Location = tournament.Location ?? string.Empty;
		GameDuration = tournament.GameDuration;
		GameIncrement = tournament.GameIncrement;
		IsFide = tournament.IsFide;
		NationalFederationId = tournament.NationalFederationId;
		NationalKFactor = tournament.NationalKFactor;
		isNationalKFactorCustomized = tournament.NationalKFactor.HasValue;
		UpdateDefaultNationalKFactor(NationalFederationId);
	}

	public void SetGameDuration(int? minutes)
	{
		GameDuration = minutes.HasValue ? TimeSpan.FromMinutes(minutes.Value) : null;
		UpdateDefaultNationalKFactor(NationalFederationId);
	}

	public void SetGameIncrement(int? seconds)
	{
		GameIncrement = seconds.HasValue ? TimeSpan.FromSeconds(seconds.Value) : null;
		UpdateDefaultNationalKFactor(NationalFederationId);
	}

	public void SetNationalKFactor(int? value)
	{
		isNationalKFactorCustomized = true;
		NationalKFactor = value;
	}

	public void ChangeNationalFederation(uint? federationId)
	{
		isNationalKFactorCustomized = false;
		NationalKFactor = null;
		UpdateDefaultNationalKFactor(federationId);
	}

	public async Task<bool> LoadNationalFederationsAsync()
	{
		try
		{
			NationalFederations = await tournamentsService.GetNationalFederationsAsync();
			return true;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentLoadError);
			return false;
		}
	}

	private void UpdateDefaultNationalKFactor(uint? federationId)
	{
		if (isNationalKFactorCustomized || federationId != FederationModel.FadaId)
			return;

		NationalKFactor = GameDuration.HasValue && GameIncrement.HasValue
			? fadaRatingsService.GetNationalKFactor(GameDuration.Value, GameIncrement.Value)
			: null;
	}

	private async Task SaveCommandExecuteAsync()
	{
		try
		{
			if (!ValidateControls())
				return;

			var tournament = new TournamentModel
							 {
								 Id = tournamentId,
								 Name = Name.Trim(),
								 StartDate = StartDate.EnsureNotNull().Value,
								 EndDate = EndDate,
								 Location = Location.IsNullOrWhiteSpace() ? null : Location.Trim(),
								 GameDuration = GameDuration,
								 GameIncrement = GameIncrement,
								 IsFide = IsFide,
								 NationalFederationId = NationalFederationId,
								 NationalKFactor = NationalKFactor
							 };
			tournamentId = await tournamentsService.SaveAsync(tournament);
		}
		catch (DbException exception)
		{
			analyticsService.SendError(exception);
			await (exception.Error switch
				   {
					   DbErrorEnum.Duplicate => alertService.ShowToastAsync(Text.TournamentDuplicateError),
					   DbErrorEnum.NotFound => alertService.ShowToastAsync(Text.TournamentNotFoundError),
					   _ => alertService.ShowToastAsync(Text.TournamentDatabaseError)
				   });
			return;
		}
		catch (TournamentRatingSystemException exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.RatingSystemRequirementsError);
			return;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentSaveError);
			return;
		}

		try
		{
			analyticsService.SendEvent(EventEnum.TournamentEditSaved);
			// Remove the editor from the back stack before opening the newly created tournament.
			await navigationService.GoBackAsync();
			if (IsCreating)
				await navigationService.GoToTournamentDetailAsync(tournamentId);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.TournamentNavigationError);
		}
	}

	private async Task CancelCommandExecuteAsync()
	{
		analyticsService.SendEvent(EventEnum.TournamentEditCanceled);
		await navigationService.GoBackAsync();
	}
}