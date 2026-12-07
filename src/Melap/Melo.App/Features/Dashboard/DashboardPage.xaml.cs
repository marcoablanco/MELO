namespace Melo.App.Features.Dashboard;

using Melo.App.Controls;
using Melo.Logic.Models;
using Melo.Logic.Services.Analytics;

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

		BtnSearch.Command = ViewModel.SearchCommand;
		BtnOpenTournamentUrl.Command = ViewModel.OpenTournamentUrlCommand;
		BtnProfiles.Command = ViewModel.ProfilesCommand;
		BtnSettings.Command = ViewModel.SettingsCommand;

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.TournamentUrl, v => v.BtnOpenTournamentUrl.CommandParameter));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.ActiveProfileName, v => v.LblProfile.Text));

		disposables.Add(this.Bind(ViewModel, vm => vm.TournamentUrl, v => v.TxtTournamentUrl.Text));

		disposables.Add(ViewModel.WhenAnyValue(vm => vm.PlayerTournaments)
								 .Do(pt => LblNoPlayerTournaments.IsVisible = pt.Count == 0, analyticsService.TrackError)
								 .Subscribe(pt => BindableLayout.SetItemsSource(StackPlayerTournaments, pt), analyticsService.TrackError));
	}
}