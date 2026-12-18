namespace Notelo.App.Features.Tournaments.Games;

using System.Globalization;
using Notelo.App.Bases;
using Notelo.App.Features.Tournaments.Rounds;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Tournaments;
using ReactiveUI.SourceGenerators;

public partial class GamesViewModel : BaseViewModel
{
	private readonly IGamesService gamesService;
	private readonly ITournamentParticipationsService participationsService;
	private readonly IRoundResultsWithoutOpponentService roundResultsWithoutOpponentService;
	private readonly IAnalyticsService analyticsService;
	private readonly IAlertService alertService;
	private readonly INavigationService navigationService;
	private uint tournamentId;
	private uint roundId;
	private uint? gameId;
	private uint? soloResultId;
	private int suggestedSoloTypeIndex;
	private List<GameModel> games;
	private List<ParticipationModel> participants;
	private List<RoundResultWithoutOpponentModel> soloResults;

	public GamesViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		gamesService = serviceProvider.GetRequiredService<IGamesService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
		roundResultsWithoutOpponentService = serviceProvider.GetRequiredService<IRoundResultsWithoutOpponentService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		games = new List<GameModel>();
		participants = new List<ParticipationModel>();
		soloResults = new List<RoundResultWithoutOpponentModel>();
		Games = new List<RoundUIModel>();
		SoloResults = new List<RoundUIModel>();
		ParticipantNames = new List<string>();
		OutcomeNames = new List<string> { Text.GamePending, Text.GameFirstWin, Text.GameDraw, Text.GameSecondWin, Text.GameBothLose };
		PlayedNames = new List<string> { Text.GameUnknown, Text.GamePlayed, Text.GameNotPlayed };
		OverrideNames = new List<string> { Text.GameAutomatic, Text.GameInclude, Text.GameExclude };
		SoloTypeNames = new List<string> { Text.SoloAssigned, Text.SoloRequested, Text.SoloRest, Text.SoloNoPoints, Text.SoloForfeit };
		SoloPoints = roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.AssignedBye).ToString(CultureInfo.CurrentUICulture);
		SoloReason = string.Empty;
		FirstIndex = -1;
		SecondIndex = -1;
		SoloParticipantIndex = -1;
		SelectCommand = CreateCommand<uint>(Select);
		NewCommand = CreateCommand(New);
		SaveCommand = CreateCommand(SaveAsync);
		DeleteCommand = CreateCommand(DeleteAsync);
		RetryCommand = CreateCommand(LoadAsync);
		SelectSoloCommand = CreateCommand<uint>(SelectSolo);
		NewSoloCommand = CreateCommand(NewSolo);
		SaveSoloCommand = CreateCommand(SaveSoloAsync);
		DeleteSoloCommand = CreateCommand(DeleteSoloAsync);
		AddPlayerCommand = CreateCommand(AddPlayerAsync);
		AddAnonymousCommand = CreateCommand(AddAnonymousAsync);
		this.WhenAnyValue(viewModel => viewModel.SoloTypeIndex)
			.Subscribe(UpdateSuggestedSoloPoints, analyticsService.SendError);
	}

	[Reactive] public partial List<RoundUIModel> Games { get; private set; }
	[Reactive] public partial List<RoundUIModel> SoloResults { get; private set; }
	[Reactive] public partial List<string> ParticipantNames { get; private set; }
	[Reactive] public partial int FirstIndex { get; set; }
	[Reactive] public partial int SecondIndex { get; set; }
	[Reactive] public partial int OutcomeIndex { get; set; }
	[Reactive] public partial int PlayedIndex { get; set; }
	[Reactive] public partial int FideIndex { get; set; }
	[Reactive] public partial int FadaIndex { get; set; }
	[Reactive] public partial bool FirstAbsent { get; set; }
	[Reactive] public partial bool SecondAbsent { get; set; }
	[Reactive] public partial bool IsEditing { get; private set; }
	[Reactive] public partial bool IsLoaded { get; private set; }
	[Reactive] public partial int SoloParticipantIndex { get; set; }
	[Reactive] public partial int SoloTypeIndex { get; set; }
	[Reactive] public partial string SoloPoints { get; set; }
	[Reactive] public partial string SoloReason { get; set; }
	[Reactive] public partial int SoloPlayedIndex { get; set; }
	[Reactive] public partial bool SoloAbsent { get; set; }
	[Reactive] public partial bool IsEditingSolo { get; private set; }

	public List<string> OutcomeNames { get; }
	public List<string> PlayedNames { get; }
	public List<string> OverrideNames { get; }
	public List<string> SoloTypeNames { get; }
	public ReactiveCommand<uint, RxVoid> SelectCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> NewCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> RetryCommand { get; }
	public ReactiveCommand<uint, RxVoid> SelectSoloCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> NewSoloCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SaveSoloCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteSoloCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddPlayerCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> AddAnonymousCommand { get; }

	public void SetData(uint tournament, uint round)
	{
		ArgumentOutOfRangeException.ThrowIfZero(tournament);
		ArgumentOutOfRangeException.ThrowIfZero(round);
		tournamentId = tournament;
		roundId = round;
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
			var firstId = FirstIndex >= 0 && FirstIndex < participants.Count ? (uint?)participants[FirstIndex].Id : null;
			var secondId = SecondIndex >= 0 && SecondIndex < participants.Count ? (uint?)participants[SecondIndex].Id : null;
			var soloParticipantId = SoloParticipantIndex >= 0 && SoloParticipantIndex < participants.Count
				? (uint?)participants[SoloParticipantIndex].Id : null;
			var loadedParticipants = await participationsService.GetAllAsync(tournamentId);
			var loadedGames = await gamesService.GetAllAsync(tournamentId, roundId);
			var loadedSoloResults = await roundResultsWithoutOpponentService.GetAllAsync(tournamentId, roundId);
			participants = loadedParticipants;
			games = loadedGames;
			soloResults = loadedSoloResults;
			var names = participants.Select(participant =>
				string.Format(CultureInfo.CurrentUICulture, Text.GameParticipantFormat, participant.PlayerName,
					participant.Club ?? Text.Unavailable, participant.FideRating?.ToString(CultureInfo.CurrentUICulture) ?? Text.NoRating)).ToList();
			var duplicatedNames = names.GroupBy(name => name)
				.Where(group => group.Count() > 1)
				.Select(group => group.Key)
				.ToHashSet();
			var occurrences = new Dictionary<string, int>();
			for (var index = 0; index < names.Count; index++)
			{
				var name = names[index];
				if (!duplicatedNames.Contains(name))
					continue;
				occurrences.TryGetValue(name, out var occurrence);
				occurrences[name] = ++occurrence;
				names[index] = string.Format(CultureInfo.CurrentUICulture, Text.GameDuplicateNameFormat, name, occurrence);
			}
			ParticipantNames = names;
			FirstIndex = firstId.HasValue ? participants.FindIndex(item => item.Id == firstId.Value) : -1;
			SecondIndex = secondId.HasValue ? participants.FindIndex(item => item.Id == secondId.Value) : -1;
			SoloParticipantIndex = soloParticipantId.HasValue ? participants.FindIndex(item => item.Id == soloParticipantId.Value) : -1;
			Games = games.Select(game => new RoundUIModel(game.Id,
				string.Format(CultureInfo.CurrentUICulture, Text.GamePairFormat,
					ParticipantName(game.FirstParticipationId), ParticipantName(game.SecondParticipationId),
					OutcomeNames[(int?)game.Outcome ?? 0]), SelectCommand)).ToList();
			SoloResults = soloResults.Select(result => new RoundUIModel(result.Id,
				string.Format(CultureInfo.CurrentUICulture, Text.SoloFormat, ParticipantName(result.ParticipationId),
					SoloTypeNames[(int)result.Type - 1], result.Points), SelectSoloCommand)).ToList();
			IsLoaded = true;
		}
		catch (Exception exception)
		{
			IsLoaded = false;
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GamesLoadError);
		}
	}

	private string ParticipantName(uint id)
	{
		var index = participants.FindIndex(participant => participant.Id == id);
		if (index < 0)
			throw new InvalidOperationException("A game references a missing participant.");
		return ParticipantNames[index];
	}

	private void Select(uint id)
	{
		var game = games.Single(item => item.Id == id);
		gameId = id;
		FirstIndex = participants.FindIndex(item => item.Id == game.FirstParticipationId);
		SecondIndex = participants.FindIndex(item => item.Id == game.SecondParticipationId);
		OutcomeIndex = (int?)game.Outcome ?? 0;
		PlayedIndex = ToIndex(game.WasPlayed);
		FideIndex = ToIndex(game.CountsForFide);
		FadaIndex = ToIndex(game.CountsForFada);
		FirstAbsent = game.FirstAbsent == true;
		SecondAbsent = game.SecondAbsent == true;
		IsEditing = true;
	}

	private void New()
	{
		gameId = null;
		FirstIndex = -1;
		SecondIndex = -1;
		OutcomeIndex = 0;
		PlayedIndex = 0;
		FideIndex = 0;
		FadaIndex = 0;
		FirstAbsent = false;
		SecondAbsent = false;
		IsEditing = false;
	}

	private async Task SaveAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.GamesLoadError);
			return;
		}
		if (FirstIndex < 0 || FirstIndex >= participants.Count || SecondIndex < 0 || SecondIndex >= participants.Count ||
			OutcomeIndex < 0 || OutcomeIndex >= OutcomeNames.Count || PlayedIndex < 0 || PlayedIndex > 2 ||
			FideIndex < 0 || FideIndex > 2 || FadaIndex < 0 || FadaIndex > 2)
		{
			await alertService.ShowToastAsync(Text.GameInvalid);
			return;
		}
		try
		{
			var game = new GameModel
			{
				Id = gameId ?? 0, TournamentId = tournamentId, RoundId = roundId,
				FirstParticipationId = participants[FirstIndex].Id,
				SecondParticipationId = participants[SecondIndex].Id,
				Outcome = OutcomeIndex == 0 ? null : (MatchOutcomeEnum)OutcomeIndex,
				WasPlayed = FromIndex(PlayedIndex), FirstAbsent = FirstAbsent, SecondAbsent = SecondAbsent,
				CountsForFide = FromIndex(FideIndex), CountsForFada = FromIndex(FadaIndex)
			};
			gameId = await gamesService.SaveAsync(game);
			IsEditing = true;
		}
		catch (ArgumentException exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GameInvalid);
			return;
		}
		catch (DbException exception) when (exception.Error == DbErrorEnum.Duplicate)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GameDuplicate);
			return;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GameSaveError);
			return;
		}
		await LoadAsync();
	}

	private async Task DeleteAsync()
	{
		if (!IsLoaded || !gameId.HasValue)
		{
			await alertService.ShowToastAsync(Text.GamesLoadError);
			return;
		}
		if (!await alertService.ShowConfirmationAsync(Text.DeleteGame, Text.DeleteGameConfirmation, Text.DeleteGame, Text.Cancel))
			return;
		try
		{
			await gamesService.DeleteAsync(tournamentId, roundId, gameId.Value);
			New();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GameDeleteError);
			return;
		}
		await LoadAsync();
	}

	private int ToIndex(bool? value)
	{
		return value.HasValue ? (value.Value ? 1 : 2) : 0;
	}

	private void SelectSolo(uint id)
	{
		var result = soloResults.Single(item => item.Id == id);
		soloResultId = id;
		SoloParticipantIndex = participants.FindIndex(item => item.Id == result.ParticipationId);
		SoloTypeIndex = (int)result.Type - 1;
		SoloPoints = result.Points.ToString(CultureInfo.CurrentUICulture);
		SoloReason = result.Reason ?? string.Empty;
		SoloPlayedIndex = ToIndex(result.WasPlayed);
		SoloAbsent = result.Absent == true;
		IsEditingSolo = true;
	}

	private void NewSolo()
	{
		soloResultId = null;
		SoloParticipantIndex = -1;
		SoloTypeIndex = 0;
		SoloPoints = roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.AssignedBye).ToString(CultureInfo.CurrentUICulture);
		SoloReason = string.Empty;
		SoloPlayedIndex = 0;
		SoloAbsent = false;
		IsEditingSolo = false;
	}

	private void UpdateSuggestedSoloPoints(int index)
	{
		if (index < 0 || index >= SoloTypeNames.Count || index == suggestedSoloTypeIndex)
			return;
		suggestedSoloTypeIndex = index;
		SoloPoints = roundResultsWithoutOpponentService.GetSuggestedPoints((RoundResultWithoutOpponentTypeEnum)(index + 1))
			.ToString(CultureInfo.CurrentUICulture);
	}

	private async Task SaveSoloAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.GamesLoadError);
			return;
		}
		if (SoloParticipantIndex < 0 || SoloParticipantIndex >= participants.Count ||
			SoloTypeIndex < 0 || SoloTypeIndex >= SoloTypeNames.Count ||
			SoloPlayedIndex < 0 || SoloPlayedIndex > 2 ||
			!decimal.TryParse(SoloPoints, NumberStyles.Number, CultureInfo.CurrentUICulture, out var points))
		{
			await alertService.ShowToastAsync(Text.SoloInvalid);
			return;
		}
		try
		{
			var result = new RoundResultWithoutOpponentModel
			{
				Id = soloResultId ?? 0, TournamentId = tournamentId, RoundId = roundId,
				ParticipationId = participants[SoloParticipantIndex].Id, Type = (RoundResultWithoutOpponentTypeEnum)(SoloTypeIndex + 1),
				Points = points, Reason = SoloReason, WasPlayed = FromIndex(SoloPlayedIndex), Absent = SoloAbsent
			};
			soloResultId = await roundResultsWithoutOpponentService.SaveAsync(result);
			IsEditingSolo = true;
		}
		catch (ArgumentException exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SoloInvalid);
			return;
		}
		catch (DbException exception) when (exception.Error == DbErrorEnum.Duplicate)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SoloDuplicate);
			return;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SoloSaveError);
			return;
		}
		await LoadAsync();
	}

	private async Task DeleteSoloAsync()
	{
		if (!IsLoaded || !soloResultId.HasValue)
		{
			await alertService.ShowToastAsync(Text.GamesLoadError);
			return;
		}
		if (!await alertService.ShowConfirmationAsync(Text.DeleteSolo, Text.DeleteSoloConfirmation, Text.DeleteSolo, Text.Cancel))
			return;
		try
		{
			await roundResultsWithoutOpponentService.DeleteAsync(tournamentId, roundId, soloResultId.Value);
			NewSolo();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SoloDeleteError);
			return;
		}
		await LoadAsync();
	}

	private async Task AddPlayerAsync()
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

	private bool? FromIndex(int index)
	{
		return index == 0 ? null : index == 1;
	}
}
