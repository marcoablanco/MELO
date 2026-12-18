namespace Notelo.App.Features.Tournaments.Games;

using System.Globalization;
using Notelo.App.Controls.Validations;
using Notelo.App.Features.Tournaments.Strings;
using Notelo.Logic.Services.Analytics;

public partial class GamesPage
{
	private readonly IAnalyticsService analyticsService;

	public GamesPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		PckOutcome.ItemsSource = ViewModel.OutcomeNames;
		PckPlayed.ItemsSource = ViewModel.PlayedNames;
		PckFide.ItemsSource = ViewModel.OverrideNames;
		PckFada.ItemsSource = ViewModel.OverrideNames;
		PckSoloType.ItemsSource = ViewModel.SoloTypeNames;
		PckSoloPlayed.ItemsSource = ViewModel.PlayedNames;
		PckPersonalOutcome.ItemsSource = ViewModel.OutcomeNames;
		PckPersonalPlayed.ItemsSource = ViewModel.IsPersonalResultEditor
			? new List<string> { Text.Yes, Text.No, Text.GameUnknown }
			: new List<string> { Text.Yes, Text.No };
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.PersonalParticipantNames,
			page => page.PckPersonalFirst.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.PersonalParticipantNames,
			page => page.PckPersonalSecond.ItemsSource));
		if (ViewModel.IsNewPersonalGame || ViewModel.IsPersonalResultEditor)
		{
			disposables.Add(this.Bind(ViewModel, vm => vm.FirstIndex, page => page.PckPersonalFirst.SelectedIndex));
			disposables.Add(this.Bind(ViewModel, vm => vm.SecondIndex, page => page.PckPersonalSecond.SelectedIndex));
			disposables.Add(this.Bind(ViewModel, vm => vm.OutcomeIndex, page => page.PckPersonalOutcome.SelectedIndex));
		}
		else
		{
			disposables.Add(this.Bind(ViewModel, vm => vm.FirstIndex, page => page.PckFirst.SelectedIndex));
			disposables.Add(this.Bind(ViewModel, vm => vm.SecondIndex, page => page.PckSecond.SelectedIndex));
			disposables.Add(this.Bind(ViewModel, vm => vm.OutcomeIndex, page => page.PckOutcome.SelectedIndex));
		}
		disposables.Add(this.Bind(ViewModel, vm => vm.FirstAnonymousFide, page => page.TxtFirstAnonymousFide.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FirstAnonymousFada, page => page.TxtFirstAnonymousFada.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SecondAnonymousFide, page => page.TxtSecondAnonymousFide.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SecondAnonymousFada, page => page.TxtSecondAnonymousFada.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.PersonalPlayedIndex, page => page.PckPersonalPlayed.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.RoundNumberText, page => page.TxtPersonalRound.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.FirstAbsent, page => page.SwtPersonalFirstAbsent.IsToggled));
		disposables.Add(this.Bind(ViewModel, vm => vm.SecondAbsent, page => page.SwtPersonalSecondAbsent.IsToggled));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchFirstCommand, page => page.BtnSearchFirst.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchSecondCommand, page => page.BtnSearchSecond.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreateFirstCommand, page => page.BtnCreateFirst.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreateSecondCommand, page => page.BtnCreateSecond.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SwapColorsCommand, page => page.BtnPersonalSwap.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CancelCommand, page => page.BtnPersonalCancel.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CancelCommand, page => page.BtnCancelSolo.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnPersonalSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteCommand, page => page.BtnPersonalDelete.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.RetryCommand, page => page.BtnPersonalRetry.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckFirst.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.PersonalEstimate, page => page.LblPersonalEstimate.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckSecond.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckSoloParticipant.ItemsSource));
		disposables.Add(this.Bind(ViewModel, vm => vm.RoundNumberText, page => page.TxtRoundNumber.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsNewPersonalGame, page => page.TxtRoundNumber.IsVisible));
		disposables.Add(this.Bind(ViewModel, vm => vm.PlayedIndex, page => page.PckPlayed.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.FideIndex, page => page.PckFide.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.FadaIndex, page => page.PckFada.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.FirstAbsent, page => page.SwtFirstAbsent.IsToggled));
		disposables.Add(this.Bind(ViewModel, vm => vm.SecondAbsent, page => page.SwtSecondAbsent.IsToggled));
		disposables.Add(this.Bind(ViewModel, vm => vm.SoloParticipantIndex, page => page.PckSoloParticipant.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.SoloTypeIndex, page => page.PckSoloType.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.SoloPoints, page => page.TxtSoloPoints.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SoloReason, page => page.TxtSoloReason.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.SoloPlayedIndex, page => page.PckSoloPlayed.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.SoloAbsent, page => page.SwtSoloAbsent.IsToggled));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.NewCommand, page => page.BtnNew.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteCommand, page => page.BtnDelete.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.RetryCommand, page => page.BtnRetry.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveSoloCommand, page => page.BtnSaveSolo.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.NewSoloCommand, page => page.BtnNewSolo.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteSoloCommand, page => page.BtnDeleteSolo.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.AddPlayerCommand, page => page.BtnAddPlayer.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.AddAnonymousCommand, page => page.BtnAddAnonymous.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ToggleAdvancedCommand, page => page.BtnAdvanced.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SwapColorsCommand, page => page.BtnSwapColors.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditing, page => page.BtnDelete.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditingSolo, page => page.BtnDeleteSolo.IsVisible));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.LockFirst)
			.Subscribe(locked =>
			{
				PckFirst.IsEnabled = !locked;
				UpdatePersonalGameDisplay();
			}, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.LockSecond)
			.Subscribe(locked =>
			{
				PckSecond.IsEnabled = !locked;
				UpdatePersonalGameDisplay();
			}, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsPersonal)
			.Subscribe(isPersonal => PckSoloParticipant.IsEnabled = !isPersonal, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.SoloResults).Subscribe(items =>
			BindableLayout.SetItemsSource(LstSolo, items), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Games).Subscribe(items =>
		{
			BindableLayout.SetItemsSource(LstGames, items);
			UpdateLoadingState();
		}, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsLoaded).Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsNewPersonalGame)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsNewPersonalSolo)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsPersonalGameEditor)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsPersonalSoloEditor)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsPersonalResultEditor)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.PersonalPlayedIndex)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsEditing)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsEditingSolo)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsAdvancedExpanded)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsSoloExpanded)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ParticipantNames)
			.Subscribe(_ => UpdatePersonalPlayerLabels(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.FirstIndex)
			.Subscribe(_ => { UpdatePersonalPlayerLabels(); UpdateAnonymousRatings(); }, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.SecondIndex)
			.Subscribe(_ => { UpdatePersonalPlayerLabels(); UpdateAnonymousRatings(); }, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.PersonalParticipantNames)
			.Subscribe(_ => UpdateAnonymousRatings(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ShowFideRating)
			.Subscribe(_ => UpdateAnonymousRatings(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.ShowFadaRating)
			.Subscribe(_ => UpdateAnonymousRatings(), analyticsService.SendError));
	}

	private void UpdateAnonymousRatings()
	{
		var anonymousIndex = ViewModel.PersonalParticipantNames.Count - 1;
		StkFirstAnonymousRatings.IsVisible = anonymousIndex >= 0 && ViewModel.FirstIndex == anonymousIndex;
		StkSecondAnonymousRatings.IsVisible = anonymousIndex >= 0 && ViewModel.SecondIndex == anonymousIndex;
		TxtFirstAnonymousFide.IsVisible = ViewModel.ShowFideRating;
		TxtSecondAnonymousFide.IsVisible = ViewModel.ShowFideRating;
		TxtFirstAnonymousFada.IsVisible = ViewModel.ShowFadaRating;
		TxtSecondAnonymousFada.IsVisible = ViewModel.ShowFadaRating;
		var controls = new List<IValidatableControl>();
		if (StkFirstAnonymousRatings.IsVisible)
		{
			if (ViewModel.ShowFideRating)
				controls.Add(TxtFirstAnonymousFide);
			if (ViewModel.ShowFadaRating)
				controls.Add(TxtFirstAnonymousFada);
		}
		if (StkSecondAnonymousRatings.IsVisible)
		{
			if (ViewModel.ShowFideRating)
				controls.Add(TxtSecondAnonymousFide);
			if (ViewModel.ShowFadaRating)
				controls.Add(TxtSecondAnonymousFada);
		}
		SetValidationControls(controls.ToArray());
	}

	private void UpdateLoadingState()
	{
		LblEmpty.IsVisible = ViewModel.IsLoaded && !ViewModel.IsNewPersonalGame && ViewModel.Games.Count == 0;
		LblGamesDescription.IsVisible = !ViewModel.IsNewPersonalGame;
		BtnNew.IsVisible = ViewModel.IsEditing && !ViewModel.IsNewPersonalGame;
		BtnNewSolo.IsVisible = ViewModel.IsEditingSolo && !ViewModel.IsNewPersonalGame;
		TxtRoundNumber.IsEnabled = !ViewModel.IsEditing && !ViewModel.IsEditingSolo;
		BtnRetry.IsVisible = !ViewModel.IsLoaded;
		Title = ViewModel.IsNewPersonalGame ? Text.PersonalAddGame : Text.GamesTitle;
		LblTitle.IsVisible = !ViewModel.IsNewPersonalGame;
		LblPersonalEstimate.IsVisible = ViewModel.IsPersonal && !ViewModel.IsNewPersonalGame;
		BtnSwapColors.IsVisible = ViewModel.IsPersonal;
		BtnSwapColors.IsEnabled = ViewModel.IsLoaded;
		UpdatePersonalGameDisplay();
		BtnAdvanced.IsVisible = ViewModel.IsNewPersonalGame;
		StkAdvanced.IsVisible = !ViewModel.IsNewPersonalGame || ViewModel.IsAdvancedExpanded;
		BtnAdvanced.Text = ViewModel.IsAdvancedExpanded ? Text.HideGameOptions : Text.ShowGameOptions;
		var isPersonalGame = ViewModel.IsNewPersonalGame || ViewModel.IsPersonalGameEditor;
		var isPersonalSolo = ViewModel.IsNewPersonalSolo || ViewModel.IsPersonalSoloEditor;
		var isPersonalResult = isPersonalGame || isPersonalSolo || ViewModel.IsPersonalResultEditor;
		GridRoundHeader.IsVisible = isPersonalResult;
		TxtPersonalRound.IsEnabled = !ViewModel.IsEditing && !ViewModel.IsEditingSolo;
		StkPersonalGame.IsVisible = isPersonalGame && ViewModel.IsLoaded;
		StkExistingGames.IsVisible = !isPersonalResult;
		StkSolo.IsVisible = !isPersonalGame && (!isPersonalResult || (isPersonalSolo && ViewModel.IsLoaded));
		LstSolo.IsVisible = !isPersonalSolo;
		BtnNewSolo.IsVisible = ViewModel.IsEditingSolo && !isPersonalSolo && !ViewModel.IsNewPersonalGame;
		BtnCancelSolo.IsVisible = isPersonalSolo;
		BtnPersonalDelete.IsVisible = ViewModel.IsPersonalGameEditor && ViewModel.IsEditing;
		BtnPersonalRetry.IsVisible = isPersonalResult && !ViewModel.IsLoaded;
		StkPersonalAbsences.IsVisible = ViewModel.PersonalPlayedIndex == 1;
		Title = isPersonalSolo ? Text.SoloTitle : isPersonalGame ? Text.PersonalAddGame : Text.GamesTitle;
	}

	private void UpdatePersonalGameDisplay()
	{
		if (ViewModel.IsNewPersonalGame || ViewModel.IsPersonalResultEditor)
			return;
		PckFirst.IsVisible = !ViewModel.IsNewPersonalGame || !ViewModel.LockFirst;
		PckSecond.IsVisible = !ViewModel.IsNewPersonalGame || !ViewModel.LockSecond;
		LblPersonalWhite.IsVisible = ViewModel.IsNewPersonalGame && ViewModel.LockFirst;
		LblPersonalBlack.IsVisible = ViewModel.IsNewPersonalGame && ViewModel.LockSecond;
		UpdatePersonalPlayerLabels();
		PckFirst.Hint = ViewModel.IsNewPersonalGame ? Text.GameOpponentWhite : Text.GameFirst;
		PckSecond.Hint = ViewModel.IsNewPersonalGame ? Text.GameOpponentBlack : Text.GameSecond;
		BtnSwapColors.Text = ViewModel.LockSecond ? Text.SwapFromBlack : Text.SwapFromWhite;
		if (ViewModel.IsNewPersonalGame)
		{
			var firstWin = ViewModel.LockSecond ? Text.GameOpponentWin : Text.GamePersonalWin;
			var secondWin = ViewModel.LockSecond ? Text.GamePersonalWin : Text.GameOpponentWin;
			PckOutcome.ItemsSource = new List<string> { Text.GamePending, firstWin, Text.GameDraw, secondWin, Text.GameBothLose };
		}
		else
			PckOutcome.ItemsSource = ViewModel.OutcomeNames;
	}

	private void UpdatePersonalPlayerLabels()
	{
		if (!ViewModel.IsNewPersonalGame)
			return;
		if (ViewModel.FirstIndex >= 0 && ViewModel.FirstIndex < ViewModel.ParticipantNames.Count)
			LblPersonalWhite.Text = string.Format(CultureInfo.CurrentUICulture, Text.GameColorPlayer,
				Text.GameFirst, ViewModel.ParticipantNames[ViewModel.FirstIndex]);
		else
			LblPersonalWhite.Text = string.Empty;
		if (ViewModel.SecondIndex >= 0 && ViewModel.SecondIndex < ViewModel.ParticipantNames.Count)
			LblPersonalBlack.Text = string.Format(CultureInfo.CurrentUICulture, Text.GameColorPlayer,
				Text.GameSecond, ViewModel.ParticipantNames[ViewModel.SecondIndex]);
		else
			LblPersonalBlack.Text = string.Empty;
	}
}
