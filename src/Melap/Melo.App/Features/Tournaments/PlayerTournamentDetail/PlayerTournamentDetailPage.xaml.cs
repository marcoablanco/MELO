namespace Melo.App.Features.Tournaments.PlayerTournamentDetail;

public partial class PlayerTournamentDetailPage
{
	public PlayerTournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.TournamentName, v => v.LblTournament.Text));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.PlayerName, v => v.LblPlayer.Text));
	}
}
