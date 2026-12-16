namespace Notelo.App.Features.Dashboard;

using Notelo.App.Controls;
using Notelo.Logic.Services.Analytics;

public partial class DashboardPage
{
	private readonly IAnalyticsService analytics;

	public DashboardPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analytics = serviceProvider.GetRequiredService<IAnalyticsService>();
		InitializeComponent();
		BindableLayout.SetItemTemplate(LstTournaments, new DataTemplate(typeof(ResumeTournamentControl)));
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CreateTournamentCommand, page => page.BtnCreateTournament.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SearchTournamentCommand, page => page.BtnSearchTournament.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SettingsCommand, page => page.BtnSettings.Command));

		disposables.Add(ViewModel.WhenAnyValue(vm => vm.Tournaments)
								 .Subscribe(items => BindableLayout.SetItemsSource(LstTournaments, items), analytics.SendError));
	}
}