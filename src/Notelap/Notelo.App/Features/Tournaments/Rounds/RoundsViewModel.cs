namespace Notelo.App.Features.Tournaments.Rounds;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class RoundsViewModel : BaseViewModel
{
	private readonly IRoundsService roundsService;
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly INavigationService navigationService;
	private uint tournamentId;
	private uint? selectedRoundId;
	private List<RoundModel> rounds;

	public RoundsViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		roundsService = serviceProvider.GetRequiredService<IRoundsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		rounds = new List<RoundModel>();
		Rounds = new List<RoundUIModel>();
		NumberText = string.Empty;
		EditorTitle = Text.NewRound;
		SelectCommand = CreateCommand<uint>(Select);
		NewCommand = CreateCommand(New);
		SaveCommand = CreateCommand(SaveAsync);
		DeleteCommand = CreateCommand(DeleteAsync);
		RetryCommand = CreateCommand(LoadAsync);
		OpenGamesCommand = CreateCommand(OpenGamesAsync);
	}

	[Reactive]
	public partial List<RoundUIModel> Rounds { get; private set; }

	[Reactive]
	public partial string NumberText { get; set; }

	[Reactive]
	public partial string EditorTitle { get; private set; }

	[Reactive]
	public partial bool IsEditing { get; private set; }

	[Reactive]
	public partial bool IsLoaded { get; private set; }

	public ReactiveCommand<uint, RxVoid> SelectCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> NewCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> RetryCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> OpenGamesCommand { get; }

	public void SetData(uint id)
	{
		ArgumentOutOfRangeException.ThrowIfZero(id);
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
			rounds = await roundsService.GetAllAsync(tournamentId);
			Rounds = rounds.Select(round => new RoundUIModel(round.Id,
				string.Format(CultureInfo.CurrentUICulture, Text.RoundFormat, round.Number), SelectCommand)).ToList();
			IsLoaded = true;
		}
		catch (Exception exception)
		{
			IsLoaded = false;
			rounds = new List<RoundModel>();
			Rounds = new List<RoundUIModel>();
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.RoundsLoadError);
		}
	}

	private void Select(uint id)
	{
		var round = rounds.Single(item => item.Id == id);
		selectedRoundId = round.Id;
		NumberText = round.Number.ToString(CultureInfo.CurrentUICulture);
		EditorTitle = Text.EditRound;
		IsEditing = true;
	}

	private void New()
	{
		selectedRoundId = null;
		NumberText = string.Empty;
		EditorTitle = Text.NewRound;
		IsEditing = false;
	}

	private async Task SaveAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.RoundsLoadError);
			return;
		}
		if (!int.TryParse(NumberText, NumberStyles.Integer, CultureInfo.CurrentUICulture, out var number) || number <= 0)
		{
			await alertService.ShowToastAsync(Text.InvalidRoundNumber);
			return;
		}

		try
		{
			var round = new RoundModel { Id = selectedRoundId ?? 0, TournamentId = tournamentId, Number = number };
			selectedRoundId = await roundsService.SaveAsync(round);
			IsEditing = true;
			EditorTitle = Text.EditRound;
		}
		catch (DbException exception) when (exception.Error == DbErrorEnum.Duplicate)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.DuplicateRoundNumber);
			return;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.RoundSaveError);
			return;
		}

		await LoadAsync();
	}

	private async Task DeleteAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.RoundsLoadError);
			return;
		}
		if (!selectedRoundId.HasValue)
			return;
		var confirmed = await alertService.ShowConfirmationAsync(Text.DeleteRound, Text.DeleteRoundConfirmation,
			Text.DeleteRound, Text.Cancel);
		if (!confirmed)
			return;
		try
		{
			await roundsService.DeleteAsync(tournamentId, selectedRoundId.Value);
			New();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.RoundDeleteError);
			return;
		}
		await LoadAsync();
	}

	private async Task OpenGamesAsync()
	{
		if (!IsLoaded || !selectedRoundId.HasValue)
		{
			await alertService.ShowToastAsync(Text.RoundsLoadError);
			return;
		}
		try
		{
			await navigationService.GoToGamesAsync(tournamentId, selectedRoundId.Value);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GamesLoadError);
		}
	}
}
