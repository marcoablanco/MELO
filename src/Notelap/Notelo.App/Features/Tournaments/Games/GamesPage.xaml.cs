namespace Notelo.App.Features.Tournaments.Games;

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
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckFirst.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckSecond.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ParticipantNames, page => page.PckSoloParticipant.ItemsSource));
		disposables.Add(this.Bind(ViewModel, vm => vm.FirstIndex, page => page.PckFirst.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.SecondIndex, page => page.PckSecond.SelectedIndex));
		disposables.Add(this.Bind(ViewModel, vm => vm.OutcomeIndex, page => page.PckOutcome.SelectedIndex));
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
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditing, page => page.BtnNew.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditing, page => page.BtnDelete.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditingSolo, page => page.BtnNewSolo.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditingSolo, page => page.BtnDeleteSolo.IsVisible));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.SoloResults).Subscribe(items =>
			BindableLayout.SetItemsSource(LstSolo, items), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Games).Subscribe(items =>
		{
			BindableLayout.SetItemsSource(LstGames, items);
			UpdateLoadingState();
		}, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsLoaded).Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
	}

	private void UpdateLoadingState()
	{
		LblEmpty.IsVisible = ViewModel.IsLoaded && ViewModel.Games.Count == 0;
		BtnRetry.IsVisible = !ViewModel.IsLoaded;
	}
}
