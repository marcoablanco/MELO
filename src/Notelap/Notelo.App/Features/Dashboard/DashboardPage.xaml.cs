namespace Notelo.App.Features.Dashboard;

using Notelo.Logic.Services.Analytics;

public partial class DashboardPage
{
	private readonly IAnalyticsService analyticsService;

	public DashboardPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreateTournamentCommand, page => page.BtnCreateTournament.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchTournamentCommand, page => page.BtnSearchTournament.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SettingsCommand, page => page.BtnSettings.Command));
		disposables.Add(this.Bind(ViewModel, vm => vm.SelectedFavoriteIndex, page => page.PckFavoritePlayers.SelectedIndex));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.FavoritePlayerNames, page => page.PckFavoritePlayers.ItemsSource));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.OpenFavoriteCommand, page => page.BtnOpenFavorite.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchPlayerCommand, page => page.BtnSearchPlayer.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreatePlayerCommand, page => page.BtnCreatePlayer.Command));

		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Tournaments)
								 .Subscribe(items => BindableLayout.SetItemsSource(LstTournaments, items), analyticsService.SendError));
	}
}