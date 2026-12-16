namespace Notelo.App.Features.Tournaments.TournamentDetail;

public partial class TournamentDetailPage
{
	public TournamentDetailPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		InitializeComponent();
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.Name, v => v.LblName.Text));
		BtnEdit.Command = ViewModel.EditCommand;
		BtnSearchPlayer.Command = ViewModel.SearchPlayerCommand;
		BtnParticipation.Command = ViewModel.ParticipationCommand;
	}
}
