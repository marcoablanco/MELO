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

		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Tournaments)
								 .Subscribe(items => BindableLayout.SetItemsSource(LstTournaments, items), analyticsService.SendError));
	}
}