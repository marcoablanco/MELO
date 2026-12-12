namespace Melo.App.Features.Dashboard;

public partial class DashboardPage
{
	public DashboardPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		BtnCreateTournament.Command = ViewModel.CreateTournamentCommand;
		BtnOpenTournament.Command = ViewModel.OpenTournamentCommand;
		BtnSearchTournament.Command = ViewModel.SearchTournamentCommand;
		BtnSearchPlayer.Command = ViewModel.SearchPlayerCommand;
		BtnCreatePlayer.Command = ViewModel.CreatePlayerCommand;
		BtnSettings.Command = ViewModel.SettingsCommand;
	}
}