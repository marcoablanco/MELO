namespace Notelo.App.Features.Tournaments.ParticipationDetail;

using Notelo.Logic.Services.Analytics;

public partial class ParticipationDetailPage
{
	private readonly IAnalyticsService analyticsService;

	public ParticipationDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Name, page => page.LblName.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Details, page => page.LblDetails.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.AddRoundCommand, page => page.BtnAddRound.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.AddSoloCommand, page => page.BtnAddSolo.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.RetryCommand, page => page.BtnRetry.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.EditCommand, page => page.BtnEdit.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.LinkPlayerCommand,
			page => page.BtnLinkPlayer.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.MakeAnonymousCommand,
			page => page.BtnMakeAnonymous.Command));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Rounds)
			.Subscribe(items =>
			{
				BindableLayout.SetItemsSource(LstRounds, items);
				UpdateLoadingState();
			}, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsLoaded)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsLinked)
								 .Subscribe(isLinked =>
								 {
									 BtnLinkPlayer.IsVisible = !isLinked;
									 BtnMakeAnonymous.IsVisible = isLinked;
								 }, analyticsService.SendError));
	}

	private void UpdateLoadingState()
	{
		LayoutParticipation.IsVisible = ViewModel.IsLoaded;
		BtnRetry.IsVisible = !ViewModel.IsLoaded;
		LblNoRounds.IsVisible = ViewModel.IsLoaded && ViewModel.Rounds.Count == 0;
	}
}
