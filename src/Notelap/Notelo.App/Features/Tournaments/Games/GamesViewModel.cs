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
	private readonly IRoundsService roundsService;
	private readonly ITournamentsService tournamentsService;
	private readonly IAnalyticsService analyticsService;
	private readonly IAlertService alertService;
	private readonly INavigationService navigationService;
	private uint tournamentId;
	private uint roundId;
	private uint? personalParticipationId;
	private bool personalInitialized;
	private bool editPersonalResult;
	private uint? selectedParticipationId;
	private bool selectingFirst;
	private uint? gameId;
	private uint? soloResultId;
	private int suggestedSoloTypeIndex;
	private List<GameModel> games;
	private List<ParticipationModel> participants;
	private List<ParticipationModel> allParticipants;
	private uint? anonymousOpponentId;
	private List<RoundResultWithoutOpponentModel> soloResults;

	public GamesViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		gamesService = serviceProvider.GetRequiredService<IGamesService>();
		participationsService = serviceProvider.GetRequiredService<ITournamentParticipationsService>();
		roundResultsWithoutOpponentService = serviceProvider.GetRequiredService<IRoundResultsWithoutOpponentService>();
		roundsService = serviceProvider.GetRequiredService<IRoundsService>();
		tournamentsService = serviceProvider.GetRequiredService<ITournamentsService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		games = new List<GameModel>();
		participants = new List<ParticipationModel>();
		allParticipants = new List<ParticipationModel>();
		soloResults = new List<RoundResultWithoutOpponentModel>();
		Games = new List<RoundUIModel>();
		SoloResults = new List<RoundUIModel>();
		ParticipantNames = new List<string>();
		PersonalParticipantNames = new List<string>();
		OutcomeNames = new List<string> { Text.GamePending, Text.GameFirstWin, Text.GameDraw, Text.GameSecondWin, Text.GameBothLose };
		PlayedNames = new List<string> { Text.GameUnknown, Text.GamePlayed, Text.GameNotPlayed };
		OverrideNames = new List<string> { Text.GameAutomatic, Text.GameInclude, Text.GameExclude };
		SoloTypeNames = new List<string> { Text.SoloAssigned, Text.SoloRequested, Text.SoloRest, Text.SoloNoPoints, Text.SoloForfeit };
		SoloPoints = roundResultsWithoutOpponentService.GetSuggestedPoints(RoundResultWithoutOpponentTypeEnum.AssignedBye).ToString(CultureInfo.CurrentUICulture);
		SoloReason = string.Empty;
		PersonalEstimate = string.Empty;
		RoundNumberText = string.Empty;
		FirstAnonymousFide = string.Empty;
		FirstAnonymousFada = string.Empty;
		SecondAnonymousFide = string.Empty;
		SecondAnonymousFada = string.Empty;
		IsAdvancedExpanded = false;
		IsSoloExpanded = false;
		PersonalPlayedIndex = 0;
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
		ToggleAdvancedCommand = CreateCommand(ToggleAdvanced);
		ToggleSoloCommand = CreateCommand(ToggleSolo);
		SwapColorsCommand = CreateCommand(SwapColors);
		SearchFirstCommand = CreateCommand(SearchFirstAsync);
		SearchSecondCommand = CreateCommand(SearchSecondAsync);
		CreateFirstCommand = CreateCommand(CreateFirstAsync);
		CreateSecondCommand = CreateCommand(CreateSecondAsync);
		CancelCommand = CreateCommand(ReturnToParticipationAsync);
		this.WhenAnyValue(viewModel => viewModel.SoloTypeIndex)
			.Subscribe(UpdateSuggestedSoloPoints, analyticsService.SendError);
		this.WhenAnyValue(viewModel => viewModel.PlayedIndex)
			.Subscribe(ClearAbsencesWhenPlayed, analyticsService.SendError);
		this.WhenAnyValue(viewModel => viewModel.PersonalPlayedIndex)
			.Subscribe(UpdatePersonalPlayed, analyticsService.SendError);
	}

	[Reactive] public partial List<RoundUIModel> Games { get; private set; }
	[Reactive] public partial List<RoundUIModel> SoloResults { get; private set; }
	[Reactive] public partial List<string> ParticipantNames { get; private set; }
	[Reactive] public partial List<string> PersonalParticipantNames { get; private set; }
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
	[Reactive] public partial bool LockFirst { get; private set; }
	[Reactive] public partial bool LockSecond { get; private set; }
	[Reactive] public partial bool IsPersonal { get; private set; }
	[Reactive] public partial string PersonalEstimate { get; private set; }
	[Reactive] public partial bool IsNewPersonalGame { get; private set; }
	[Reactive] public partial string RoundNumberText { get; set; }
	[Reactive] public partial bool IsAdvancedExpanded { get; private set; }
	[Reactive] public partial bool IsSoloExpanded { get; private set; }
	[Reactive] public partial bool IsNewPersonalSolo { get; private set; }
	[Reactive] public partial int PersonalPlayedIndex { get; set; }
	[Reactive] public partial bool IsPersonalGameEditor { get; private set; }
	[Reactive] public partial bool IsPersonalSoloEditor { get; private set; }
	[Reactive] public partial bool IsPersonalResultEditor { get; private set; }
	[Reactive] public partial string FirstAnonymousFide { get; set; }
	[Reactive] public partial string FirstAnonymousFada { get; set; }
	[Reactive] public partial string SecondAnonymousFide { get; set; }
	[Reactive] public partial string SecondAnonymousFada { get; set; }
	[Reactive] public partial bool ShowFideRating { get; private set; }
	[Reactive] public partial bool ShowFadaRating { get; private set; }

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
	public ReactiveCommand<RxVoid, RxVoid> ToggleAdvancedCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> ToggleSoloCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SwapColorsCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchFirstCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> SearchSecondCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CreateFirstCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CreateSecondCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CancelCommand { get; }

	public void SetData(uint tournament, uint round, uint? participation = null)
	{
		ArgumentOutOfRangeException.ThrowIfZero(tournament);
		ArgumentOutOfRangeException.ThrowIfZero(round);
		if (participation.HasValue)
			ArgumentOutOfRangeException.ThrowIfZero(participation.Value);
		tournamentId = tournament;
		roundId = round;
		personalParticipationId = participation;
		IsPersonal = participation.HasValue;
		IsNewPersonalGame = false;
		IsNewPersonalSolo = false;
		IsPersonalGameEditor = false;
		IsPersonalSoloEditor = false;
		IsPersonalResultEditor = false;
		editPersonalResult = false;
		selectedParticipationId = null;
		personalInitialized = false;
		anonymousOpponentId = null;
	}

	public void SetDataForNewPersonalGame(uint tournament, uint participation)
	{
		ArgumentOutOfRangeException.ThrowIfZero(tournament);
		ArgumentOutOfRangeException.ThrowIfZero(participation);
		tournamentId = tournament;
		roundId = 0;
		personalParticipationId = participation;
		IsPersonal = true;
		IsNewPersonalGame = true;
		IsNewPersonalSolo = false;
		IsPersonalGameEditor = false;
		IsPersonalSoloEditor = false;
		IsPersonalResultEditor = false;
		editPersonalResult = false;
		selectedParticipationId = null;
		RoundNumberText = string.Empty;
		PersonalPlayedIndex = 0;
		IsAdvancedExpanded = false;
		IsSoloExpanded = false;
		personalInitialized = false;
		anonymousOpponentId = null;
		FirstAnonymousFide = string.Empty;
		FirstAnonymousFada = string.Empty;
		SecondAnonymousFide = string.Empty;
		SecondAnonymousFada = string.Empty;
	}

	public void SetDataForNewPersonalSolo(uint tournament, uint participation)
	{
		SetDataForNewPersonalGame(tournament, participation);
		IsNewPersonalGame = false;
		IsNewPersonalSolo = true;
	}

	public void SetDataForPersonalResult(uint tournament, uint round, uint participation)
	{
		SetData(tournament, round, participation);
		editPersonalResult = true;
		IsPersonalResultEditor = true;
	}

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadAsync();
	}

	private void ToggleAdvanced()
	{
		IsAdvancedExpanded = !IsAdvancedExpanded;
	}

	private void ToggleSolo()
	{
		IsSoloExpanded = !IsSoloExpanded;
	}

	private void SwapColors()
	{
		if (!IsLoaded)
			return;
		(FirstIndex, SecondIndex) = (SecondIndex, FirstIndex);
		(FirstAnonymousFide, SecondAnonymousFide) = (SecondAnonymousFide, FirstAnonymousFide);
		(FirstAnonymousFada, SecondAnonymousFada) = (SecondAnonymousFada, FirstAnonymousFada);
		(FirstAbsent, SecondAbsent) = (SecondAbsent, FirstAbsent);
		if (OutcomeIndex == (int)MatchOutcomeEnum.FirstWin)
			OutcomeIndex = (int)MatchOutcomeEnum.SecondWin;
		else if (OutcomeIndex == (int)MatchOutcomeEnum.SecondWin)
			OutcomeIndex = (int)MatchOutcomeEnum.FirstWin;
		(LockFirst, LockSecond) = (LockSecond, LockFirst);
	}

	private Task SearchFirstAsync()
	{
		return SearchParticipantAsync(true);
	}

	private Task SearchSecondAsync()
	{
		return SearchParticipantAsync(false);
	}

	private Task CreateFirstAsync()
	{
		return CreateParticipantAsync(true);
	}

	private Task CreateSecondAsync()
	{
		return CreateParticipantAsync(false);
	}

	private async Task SearchParticipantAsync(bool first)
	{
		try
		{
			selectingFirst = first;
			await navigationService.GoToSearchPlayerForGameAsync(tournamentId, SelectParticipation);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private async Task CreateParticipantAsync(bool first)
	{
		try
		{
			selectingFirst = first;
			await navigationService.GoToCreatePlayerForGameAsync(tournamentId, SelectParticipation, false);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}

	private void SelectParticipation(uint id)
	{
		selectedParticipationId = id;
	}

	private void ClearAbsencesWhenPlayed(int index)
	{
		if (index != 1)
			return;
		FirstAbsent = false;
		SecondAbsent = false;
	}

	private void UpdatePersonalPlayed(int index)
	{
		if ((IsNewPersonalGame || IsPersonalGameEditor) && index >= 0 && index <= 2)
			PlayedIndex = index == 2 ? 0 : index + 1;
	}

	private async Task LoadAsync()
	{
		try
		{
			var personalEditor = IsNewPersonalGame || IsPersonalResultEditor;
			var firstAnonymous = personalEditor && FirstIndex == participants.Count && PersonalParticipantNames.Count > participants.Count;
			var secondAnonymous = personalEditor && SecondIndex == participants.Count && PersonalParticipantNames.Count > participants.Count;
			var firstId = FirstIndex >= 0 && FirstIndex < participants.Count ? (uint?)participants[FirstIndex].Id : null;
			var secondId = SecondIndex >= 0 && SecondIndex < participants.Count ? (uint?)participants[SecondIndex].Id : null;
			var soloParticipantId = SoloParticipantIndex >= 0 && SoloParticipantIndex < participants.Count
				? (uint?)participants[SoloParticipantIndex].Id : null;
			var loadedParticipants = await participationsService.GetAllAsync(tournamentId);
			var tournament = await tournamentsService.GetAsync(tournamentId);
			var loadedGames = roundId == 0 ? new List<GameModel>() : await gamesService.GetAllAsync(tournamentId, roundId);
			var loadedSoloResults = roundId == 0
				? new List<RoundResultWithoutOpponentModel>()
				: await roundResultsWithoutOpponentService.GetAllAsync(tournamentId, roundId);
			allParticipants = loadedParticipants;
			participants = personalEditor
				? loadedParticipants.Where(item => item.Id == personalParticipationId || item.PlayerId.HasValue ||
					!string.IsNullOrWhiteSpace(item.PlayerName)).ToList()
				: loadedParticipants;
			ShowFideRating = tournament.IsFide;
			ShowFadaRating = tournament.NationalFederationId == FederationModel.FadaId;
			games = loadedGames;
			soloResults = loadedSoloResults;
			var names = participants.Select(FormatParticipant).ToList();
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
			var personalNames = participants.Select(participant => string.IsNullOrWhiteSpace(participant.PlayerName)
				? Text.AnonymousOpponent : participant.PlayerName).ToList();
			if (personalEditor)
				personalNames.Add(Text.AnonymousOpponent);
			PersonalParticipantNames = personalNames;
			FirstIndex = firstAnonymous ? participants.Count : firstId.HasValue ? participants.FindIndex(item => item.Id == firstId.Value) : -1;
			SecondIndex = secondAnonymous ? participants.Count : secondId.HasValue ? participants.FindIndex(item => item.Id == secondId.Value) : -1;
			if (selectedParticipationId.HasValue)
			{
				var selectedIndex = participants.FindIndex(item => item.Id == selectedParticipationId.Value);
				if (selectedIndex < 0)
					throw new InvalidOperationException("The selected participant was not found.");
				if (selectingFirst)
					FirstIndex = selectedIndex;
				else
					SecondIndex = selectedIndex;
				selectedParticipationId = null;
			}
			SoloParticipantIndex = soloParticipantId.HasValue ? participants.FindIndex(item => item.Id == soloParticipantId.Value) : -1;
			Games = games.Where(game => !personalParticipationId.HasValue ||
					game.FirstParticipationId == personalParticipationId || game.SecondParticipationId == personalParticipationId)
				.Select(game => new RoundUIModel(game.Id,
				string.Format(CultureInfo.CurrentUICulture, Text.GamePairFormat,
					ParticipantName(game.FirstParticipationId), ParticipantName(game.SecondParticipationId),
					OutcomeNames[(int?)game.Outcome ?? 0]), SelectCommand)).ToList();
			SoloResults = soloResults.Where(result => !personalParticipationId.HasValue ||
					result.ParticipationId == personalParticipationId)
				.Select(result => new RoundUIModel(result.Id,
				string.Format(CultureInfo.CurrentUICulture, Text.SoloFormat, ParticipantName(result.ParticipationId),
					SoloTypeNames[(int)result.Type - 1], result.Points), SelectSoloCommand)).ToList();
			if (personalParticipationId.HasValue && !personalInitialized)
			{
				var personalIndex = participants.FindIndex(item => item.Id == personalParticipationId.Value);
				if (personalIndex < 0)
					throw new InvalidOperationException("The selected participant was not found.");
				New();
				NewSolo();
				var personalGame = games.SingleOrDefault(item =>
					item.FirstParticipationId == personalParticipationId || item.SecondParticipationId == personalParticipationId);
				var personalSolo = soloResults.SingleOrDefault(item => item.ParticipationId == personalParticipationId);
				if (personalGame is not null)
					Select(personalGame.Id);
				if (personalSolo is not null)
					SelectSolo(personalSolo.Id);
				if (editPersonalResult)
				{
					if (personalGame is null && personalSolo is null)
						throw new InvalidOperationException("The selected result was not found.");
					var round = await roundsService.GetAsync(tournamentId, roundId);
					RoundNumberText = round.Number.ToString(CultureInfo.CurrentUICulture);
					if (personalGame is not null)
						PersonalPlayedIndex = personalGame.WasPlayed.HasValue ? (personalGame.WasPlayed.Value ? 0 : 1) : 2;
					IsPersonalGameEditor = personalGame is not null;
					IsPersonalSoloEditor = personalSolo is not null;
				}
				personalInitialized = true;
			}
			if (personalParticipationId.HasValue)
			{
				var personal = participants.Single(item => item.Id == personalParticipationId.Value);
				PersonalEstimate = FormatPersonalEstimate(personal);
			}
			IsLoaded = true;
		}
		catch (Exception exception)
		{
			IsLoaded = false;
			PersonalEstimate = string.Empty;
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GamesLoadError);
		}
	}

	private string FormatParticipant(ParticipationModel participant)
	{
		var culture = CultureInfo.CurrentUICulture;
		var name = string.IsNullOrWhiteSpace(participant.PlayerName) ? Text.AnonymousOpponent : participant.PlayerName;
		var club = participant.Club ?? Text.Unavailable;
		if (!ShowFideRating)
			return string.Format(culture, Text.GameParticipantWithoutFideFormat, name, club);

		return string.Format(culture, Text.GameParticipantFormat, name, club,
			participant.FideRating?.ToString(culture) ?? Text.NoRating);
	}

	private string FormatPersonalEstimate(ParticipationModel participant)
	{
		var culture = CultureInfo.CurrentUICulture;
		var fadaChange = participant.FadaRatingChange?.ToString("0.##", culture) ?? Text.Unavailable;
		if (!ShowFideRating)
			return string.Format(culture, Text.PersonalFadaEstimateFormat, fadaChange);

		return string.Format(culture, Text.PersonalEstimateFormat,
			participant.FideRatingChange?.ToString("0.##", culture) ?? Text.Unavailable, fadaChange);
	}

	private string ParticipantName(uint id)
	{
		var participant = allParticipants.SingleOrDefault(item => item.Id == id);
		if (participant is null)
			throw new InvalidOperationException("A game references a missing participant.");
		var index = participants.FindIndex(item => item.Id == id);
		return index < 0 ? Text.AnonymousOpponent : ParticipantNames[index];
	}

	private void Select(uint id)
	{
		var game = games.Single(item => item.Id == id);
		gameId = id;
		FirstIndex = participants.FindIndex(item => item.Id == game.FirstParticipationId);
		SecondIndex = participants.FindIndex(item => item.Id == game.SecondParticipationId);
		if (IsPersonalResultEditor && personalParticipationId.HasValue)
		{
			var opponentId = game.FirstParticipationId == personalParticipationId.Value
				? game.SecondParticipationId : game.FirstParticipationId;
			var opponent = allParticipants.Single(item => item.Id == opponentId);
			if (!opponent.PlayerId.HasValue && string.IsNullOrWhiteSpace(opponent.PlayerName))
			{
				anonymousOpponentId = opponent.Id;
				var fide = opponent.FideRating?.ToString(CultureInfo.CurrentUICulture) ?? string.Empty;
				var fada = opponent.FadaRating?.ToString(CultureInfo.CurrentUICulture) ?? string.Empty;
				if (game.FirstParticipationId == opponentId)
				{
					FirstIndex = participants.Count;
					FirstAnonymousFide = fide;
					FirstAnonymousFada = fada;
				}
				else
				{
					SecondIndex = participants.Count;
					SecondAnonymousFide = fide;
					SecondAnonymousFada = fada;
				}
			}
		}
		OutcomeIndex = (int?)game.Outcome ?? 0;
		PlayedIndex = ToIndex(game.WasPlayed);
		FideIndex = ToIndex(game.CountsForFide);
		FadaIndex = ToIndex(game.CountsForFada);
		FirstAbsent = game.FirstAbsent == true;
		SecondAbsent = game.SecondAbsent == true;
		IsEditing = true;
		LockFirst = personalParticipationId.HasValue && game.FirstParticipationId == personalParticipationId.Value;
		LockSecond = personalParticipationId.HasValue && game.SecondParticipationId == personalParticipationId.Value;
	}

	private void New()
	{
		gameId = null;
		FirstIndex = personalParticipationId.HasValue
			? participants.FindIndex(item => item.Id == personalParticipationId.Value) : -1;
		SecondIndex = -1;
		OutcomeIndex = 0;
		PlayedIndex = IsNewPersonalGame ? 1 : 0;
		FideIndex = 0;
		FadaIndex = 0;
		FirstAbsent = false;
		SecondAbsent = false;
		IsEditing = false;
		LockFirst = personalParticipationId.HasValue;
		LockSecond = false;
	}

	private async Task SaveAsync()
	{
		if (!IsLoaded)
		{
			await alertService.ShowToastAsync(Text.GamesLoadError);
			return;
		}
		var personalEditor = IsNewPersonalGame || IsPersonalGameEditor;
		var firstAnonymous = personalEditor && FirstIndex == participants.Count;
		var secondAnonymous = personalEditor && SecondIndex == participants.Count;
		if (FirstIndex < 0 || FirstIndex > participants.Count || SecondIndex < 0 || SecondIndex > participants.Count ||
			(!personalEditor && (FirstIndex == participants.Count || SecondIndex == participants.Count)) ||
			OutcomeIndex < 0 || OutcomeIndex >= OutcomeNames.Count || PlayedIndex < 0 || PlayedIndex > 2 ||
			FideIndex < 0 || FideIndex > 2 || FadaIndex < 0 || FadaIndex > 2 || FirstIndex == SecondIndex)
		{
			await alertService.ShowToastAsync(Text.GameInvalid);
			return;
		}
		if (personalParticipationId.HasValue &&
			(firstAnonymous || participants[FirstIndex].Id != personalParticipationId.Value) &&
			(secondAnonymous || participants[SecondIndex].Id != personalParticipationId.Value))
		{
			await alertService.ShowToastAsync(Text.GameInvalid);
			return;
		}
		if (!ValidateRoundNumber())
		{
			await alertService.ShowToastAsync(Text.InvalidRoundNumber);
			return;
		}
		int? fideRating = null;
		int? fadaRating = null;
		if ((firstAnonymous || secondAnonymous) &&
			(!ValidateControls() ||
			 !TryParseRating(firstAnonymous ? FirstAnonymousFide : SecondAnonymousFide, out fideRating) ||
			 !TryParseRating(firstAnonymous ? FirstAnonymousFada : SecondAnonymousFada, out fadaRating)))
		{
			await alertService.ShowToastAsync(Text.GameInvalid);
			return;
		}
		try
		{
			var targetRoundId = await GetTargetRoundIdAsync();
			var game = new GameModel
			{
				Id = gameId ?? 0, TournamentId = tournamentId, RoundId = targetRoundId,
				FirstParticipationId = firstAnonymous ? anonymousOpponentId ?? 0 : participants[FirstIndex].Id,
				SecondParticipationId = secondAnonymous ? anonymousOpponentId ?? 0 : participants[SecondIndex].Id,
				Outcome = OutcomeIndex == 0 ? null : (MatchOutcomeEnum)OutcomeIndex,
				WasPlayed = FromIndex(PlayedIndex), FirstAbsent = FirstAbsent, SecondAbsent = SecondAbsent,
				CountsForFide = FromIndex(FideIndex), CountsForFada = FromIndex(FadaIndex)
			};
			if (firstAnonymous || secondAnonymous)
			{
				gameId = await gamesService.SaveWithAnonymousOpponentAsync(game, personalParticipationId!.Value, fideRating, fadaRating);
				anonymousOpponentId = firstAnonymous ? game.FirstParticipationId : game.SecondParticipationId;
			}
			else
			{
				gameId = await gamesService.SaveAsync(game);
				anonymousOpponentId = null;
			}
			roundId = targetRoundId;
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
		if (IsNewPersonalGame || IsPersonalGameEditor)
			await ReturnToParticipationAsync();
		else
			await LoadAsync();
	}

	private bool TryParseRating(string? text, out int? rating)
	{
		rating = null;
		if (string.IsNullOrWhiteSpace(text))
			return true;
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentUICulture, out var value) || value < 0)
			return false;
		rating = value;
		return true;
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
			if (IsPersonalGameEditor)
				IsLoaded = false;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.GameDeleteError);
			return;
		}
		if (IsPersonalGameEditor)
			await ReturnToParticipationAsync();
		else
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
		SoloParticipantIndex = personalParticipationId.HasValue
			? participants.FindIndex(item => item.Id == personalParticipationId.Value) : -1;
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
		if (personalParticipationId.HasValue && participants[SoloParticipantIndex].Id != personalParticipationId.Value)
		{
			await alertService.ShowToastAsync(Text.SoloInvalid);
			return;
		}
		if (!ValidateRoundNumber())
		{
			await alertService.ShowToastAsync(Text.InvalidRoundNumber);
			return;
		}
		try
		{
			var targetRoundId = await GetTargetRoundIdAsync();
			var result = new RoundResultWithoutOpponentModel
			{
				Id = soloResultId ?? 0, TournamentId = tournamentId, RoundId = targetRoundId,
				ParticipationId = participants[SoloParticipantIndex].Id, Type = (RoundResultWithoutOpponentTypeEnum)(SoloTypeIndex + 1),
				Points = points, Reason = SoloReason, WasPlayed = FromIndex(SoloPlayedIndex), Absent = SoloAbsent
			};
			soloResultId = await roundResultsWithoutOpponentService.SaveAsync(result);
			roundId = targetRoundId;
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
		if (IsNewPersonalGame || IsNewPersonalSolo || IsPersonalSoloEditor)
			await ReturnToParticipationAsync();
		else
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
			if (IsPersonalSoloEditor)
				IsLoaded = false;
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SoloDeleteError);
			return;
		}
		if (IsPersonalSoloEditor)
			await ReturnToParticipationAsync();
		else
			await LoadAsync();
	}

	private async Task AddPlayerAsync()
	{
		try
		{
			if (IsPersonal)
				await navigationService.GoToSearchPlayerForPersonalGameAsync(tournamentId);
			else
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
			if (IsPersonal)
				await navigationService.GoToCreateOpponentAsync(tournamentId);
			else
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

	private bool ValidateRoundNumber()
	{
		return !(IsNewPersonalGame || IsNewPersonalSolo) || (int.TryParse(RoundNumberText, NumberStyles.Integer,
			CultureInfo.CurrentUICulture, out var number) && number > 0);
	}

	private async Task<uint> GetTargetRoundIdAsync()
	{
		if ((!IsNewPersonalGame && !IsNewPersonalSolo) || gameId.HasValue || soloResultId.HasValue)
			return roundId;
		var number = int.Parse(RoundNumberText, NumberStyles.Integer, CultureInfo.CurrentUICulture);
		var rounds = await roundsService.GetAllAsync(tournamentId);
		var round = rounds.SingleOrDefault(item => item.Number == number);
		if (round is not null)
			return round.Id;
		return await roundsService.SaveAsync(new RoundModel { TournamentId = tournamentId, Number = number });
	}


	private async Task ReturnToParticipationAsync()
	{
		try
		{
			await navigationService.GoBackAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.ParticipationNavigationError);
		}
	}
}
