namespace Notelo.App.Features.Tournaments.Rounds;

using Notelo.Logic.Services.Analytics;

public partial class RoundsPage
{
	private readonly IAnalyticsService analyticsService;

	public RoundsPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		disposables.Add(this.Bind(ViewModel, vm => vm.NumberText, page => page.TxtNumber.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.EditorTitle, page => page.LblEditorTitle.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, page => page.BtnSave.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.NewCommand, page => page.BtnNew.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.DeleteCommand, page => page.BtnDelete.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenGamesCommand, page => page.BtnGames.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.RetryCommand, page => page.BtnRetry.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditing, page => page.BtnNew.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditing, page => page.BtnDelete.IsVisible));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsEditing, page => page.BtnGames.IsVisible));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Rounds).Subscribe(items =>
		{
			BindableLayout.SetItemsSource(LstRounds, items);
			UpdateLoadingState();
		}, analyticsService.SendError));
		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsLoaded)
			.Subscribe(_ => UpdateLoadingState(), analyticsService.SendError));
	}

	private void UpdateLoadingState()
	{
		LblEmpty.IsVisible = ViewModel.IsLoaded && ViewModel.Rounds.Count == 0;
		BtnRetry.IsVisible = !ViewModel.IsLoaded;
	}
}
