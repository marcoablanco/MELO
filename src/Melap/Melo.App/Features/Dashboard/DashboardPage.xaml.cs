namespace Melo.App.Features.Dashboard;

using Melo.App.Controls;
using Melo.Logic.Models;

public partial class DashboardPage
{
	public DashboardPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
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
								 .Subscribe(ShowPlayerTournaments));
	}

	private void ShowPlayerTournaments(List<ResumePlayerTournamentModel> playerTournaments)
	{
		StackPlayerTournaments.Children.Clear();
		LblNoPlayerTournaments.IsVisible = playerTournaments.Count == 0;

		foreach (var playerTournament in playerTournaments)
		{
			StackPlayerTournaments.Children.Add(new ButtonControl
												{
													Text = playerTournament.TournamentName,
													Command = ViewModel.OpenPlayerTournamentCommand,
													CommandParameter = playerTournament
												});
		}
	}
}